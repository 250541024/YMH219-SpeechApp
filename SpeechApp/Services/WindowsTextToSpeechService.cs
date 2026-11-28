using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;
using SpeechApp.Models;
using Windows.Media.Core;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp.Services
{
    /// <summary>
    /// Windows'un yerleşik konuşma sentezi (Windows.Media.SpeechSynthesis) ile metni sese çevirir,
    /// oluşan WAV verisini NAudio ile çalar. NAudio çalarken duraklatma/devam ettirme
    /// ve konum bilgisi sağlar.
    ///
    /// Sentezleyici, her kelimenin seste hangi anda başladığını da bildirir (kelime sınırları);
    /// bu bilgi okunan kelimeyi ekranda vurgulamak için kullanılır.
    /// </summary>
    public sealed class WindowsTextToSpeechService : ITextToSpeechService
    {
        public const int MaxTextLength = 5000;

        private readonly SpeechSynthesizer synthesizer;
        private List<WordBoundary> words = new List<WordBoundary>();
        private WaveOut output;
        private WaveFileReader reader;
        private MemoryStream audio;
        private float volume = 1f;

        // Her yeni okuma/durdurma işleminde artar. Eski bir işlemden gelen geç olaylar
        // (ör. durdurulmuş bir okumanın PlaybackStopped olayı) bu sayede yok sayılır.
        private int operationId;

        public TtsState State { get; private set; } = TtsState.Idle;
        public TimeSpan Position => reader?.CurrentTime ?? TimeSpan.Zero;
        public TimeSpan Duration => reader?.TotalTime ?? TimeSpan.Zero;

        public event EventHandler StateChanged;
        public event EventHandler<SpeechErrorEventArgs> ErrorOccurred;

        public WindowsTextToSpeechService()
        {
            try
            {
                synthesizer = new SpeechSynthesizer();
            }
            catch (Exception ex)
            {
                throw new SpeechServiceException("Windows konuşma sentezi başlatılamadı: " + ex.Message, ex);
            }
        }

        public float Volume
        {
            get => volume;
            set
            {
                volume = Math.Clamp(value, 0f, 1f);
                if (output != null) output.Volume = volume;
            }
        }

        public IReadOnlyList<VoiceOption> GetVoices()
        {
            return SpeechSynthesizer.AllVoices
                .Select(v => new VoiceOption(v.Id, v.DisplayName, v.Language, v.Gender.ToString()))
                .ToList();
        }

        /// <summary>Okuma ve kaydetme için ortak metin/ses kontrolleri.</summary>
        private static void ValidateText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Okunacak metin boş. Önce metin kutusuna bir metin yazın.");
            if (text.Length > MaxTextLength)
                throw new ArgumentException("Metin en fazla " + MaxTextLength + " karakter olabilir.");
            if (SpeechSynthesizer.AllVoices.Count == 0)
                throw new SpeechServiceException("Bu bilgisayarda yüklü bir metin okuma sesi yok. " +
                    "Ayarlar > Saat ve dil > Konuşma bölümünden bir ses ekleyin.");
        }

        public async Task SaveToWavAsync(string text, VoiceOption voice, double rate, string path)
        {
            ValidateText(text);
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Kaydedilecek dosya yolu boş.");

            byte[] wavData;
            try
            {
                // Ayrı bir sentezleyici kullanılır: o sırada çalan bir okuma varsa onun ayarları değişmez
                using (var saver = new SpeechSynthesizer())
                {
                    saver.Voice = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Id == voice?.Id)
                                  ?? SpeechSynthesizer.DefaultVoice;
                    saver.Options.SpeakingRate = Math.Clamp(rate, 0.5, 6.0);

                    using (SpeechSynthesisStream stream = await saver.SynthesizeTextToStreamAsync(text))
                    using (Stream source = stream.AsStreamForRead())
                    using (var buffer = new MemoryStream())
                    {
                        await source.CopyToAsync(buffer);
                        wavData = buffer.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new SpeechServiceException("Metin sese dönüştürülemedi: " + ex.Message, ex);
            }

            try
            {
                // Sentezleyicinin verdiği veri zaten başlığı olan bir WAV dosyasıdır
                await File.WriteAllBytesAsync(path, wavData);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new SpeechServiceException("Ses dosyası kaydedilemedi: " + ex.Message, ex);
            }
        }

        public async Task SpeakAsync(string text, VoiceOption voice, double rate)
        {
            ValidateText(text);

            Stop();
            int myId = ++operationId;
            SetState(TtsState.Synthesizing);

            byte[] wavData;
            List<WordBoundary> boundaries;
            try
            {
                VoiceInformation selected = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Id == voice?.Id)
                                            ?? SpeechSynthesizer.DefaultVoice;
                synthesizer.Voice = selected;
                synthesizer.Options.SpeakingRate = Math.Clamp(rate, 0.5, 6.0);
                synthesizer.Options.IncludeWordBoundaryMetadata = true;

                using (SpeechSynthesisStream stream = await synthesizer.SynthesizeTextToStreamAsync(text))
                {
                    boundaries = ReadWordBoundaries(stream);
                    using (Stream source = stream.AsStreamForRead())
                    using (var buffer = new MemoryStream())
                    {
                        await source.CopyToAsync(buffer);
                        wavData = buffer.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                if (myId == operationId) SetState(TtsState.Idle);
                throw new SpeechServiceException("Metin sese dönüştürülemedi: " + ex.Message, ex);
            }

            // Sentez sürerken kullanıcı "Durdur"a bastıysa veya yeni bir okuma başladıysa bu sonucu çalma
            if (myId != operationId)
                return;

            try
            {
                audio = new MemoryStream(wavData);
                reader = new WaveFileReader(audio);
                output = new WaveOut { Volume = volume };
                output.Init(reader);
                output.PlaybackStopped += (s, e) => OnPlaybackStopped(myId, e);
                words = boundaries;
                output.Play();
                SetState(TtsState.Speaking);
            }
            catch (MmException ex)
            {
                ReleasePlayback();
                SetState(TtsState.Idle);
                throw new SpeechServiceException("Ses çıkış aygıtı açılamadı. Hoparlör veya kulaklığın bağlı olduğundan emin olun. (" + ex.Message + ")", ex);
            }
        }

        public void Pause()
        {
            if (State != TtsState.Speaking || output == null) return;
            output.Pause();
            SetState(TtsState.Paused);
        }

        public void Resume()
        {
            if (State != TtsState.Paused || output == null) return;
            output.Play();
            SetState(TtsState.Speaking);
        }

        public void Stop()
        {
            operationId++; // Devam eden sentez veya çalmanın olaylarını geçersiz kıl
            if (output != null)
            {
                output.Stop();
                ReleasePlayback();
            }
            if (State != TtsState.Idle)
                SetState(TtsState.Idle);
        }

        public WordBoundary GetCurrentWord()
        {
            if (reader == null || words.Count == 0) return null;
            TimeSpan position = reader.CurrentTime;
            WordBoundary current = null;
            foreach (WordBoundary word in words)
            {
                if (word.StartTime > position) break;
                current = word;
            }
            return current;
        }

        private void OnPlaybackStopped(int id, StoppedEventArgs e)
        {
            if (id != operationId) return; // Eski bir okumaya ait olay

            ReleasePlayback();
            SetState(TtsState.Idle);
            if (e.Exception != null)
                ErrorOccurred?.Invoke(this, new SpeechErrorEventArgs("Ses çalınırken hata oluştu: " + e.Exception.Message));
        }

        /// <summary>Sentezleyicinin verdiği kelime sınırlarını (zaman + metindeki konum) okur.</summary>
        private static List<WordBoundary> ReadWordBoundaries(SpeechSynthesisStream stream)
        {
            var result = new List<WordBoundary>();
            foreach (TimedMetadataTrack track in stream.TimedMetadataTracks)
            {
                if (track.Id != "SpeechWord") continue;
                foreach (IMediaCue cue in track.Cues)
                {
                    if (cue is SpeechCue speech && speech.StartPositionInInput.HasValue && speech.EndPositionInInput.HasValue)
                    {
                        int start = speech.StartPositionInInput.Value;
                        int length = speech.EndPositionInInput.Value - start + 1;
                        result.Add(new WordBoundary(speech.StartTime, start, length));
                    }
                }
            }
            return result.OrderBy(w => w.StartTime).ToList();
        }

        private void ReleasePlayback()
        {
            output?.Dispose();
            reader?.Dispose();
            audio?.Dispose();
            output = null;
            reader = null;
            audio = null;
            words = new List<WordBoundary>();
        }

        private void SetState(TtsState state)
        {
            State = state;
            StateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            Stop();
            synthesizer.Dispose();
        }
    }
}
