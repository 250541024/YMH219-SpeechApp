using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using SpeechApp.Models;
using Vosk;

namespace SpeechApp.Services
{
    /// <summary>
    /// Vosk kütüphanesi ile çevrimdışı (internet gerektirmeyen) Türkçe konuşma tanıma.
    /// Mikrofon sesi NAudio ile 16 kHz, 16 bit, mono olarak alınır ve parça parça
    /// Vosk tanıyıcısına verilir. Vosk her parçadan sonra ya ara sonuç (partial)
    /// ya da cümle bittiyse kesin sonuç (result) üretir.
    /// </summary>
    public sealed class VoskSpeechToTextService : ISpeechToTextService
    {
        private const int SampleRate = 16000;

        // Bu süre boyunca mikrofondan hiç ses gelmezse kullanıcı uyarılır (gizlilik ayarı kapalı olabilir)
        private static readonly TimeSpan SilenceWarningAfter = TimeSpan.FromSeconds(4);

        private readonly object recognizerLock = new object();
        private Model model;
        private VoskRecognizer recognizer;
        private WaveIn waveIn;
        private DateTime listeningStartedAt;
        private bool anySoundReceived;
        private bool silenceWarningSent;

        public bool IsModelLoaded => model != null;
        public string ModelPath { get; private set; }
        public bool IsListening { get; private set; }

        public event EventHandler<PartialResultEventArgs> PartialResult;
        public event EventHandler<TranscriptEventArgs> FinalResult;
        public event EventHandler<AudioLevelEventArgs> LevelChanged;
        public event EventHandler ListeningChanged;
        public event EventHandler<SpeechErrorEventArgs> ErrorOccurred;

        public VoskSpeechToTextService()
        {
            Vosk.Vosk.SetLogLevel(-1); // Vosk'un konsola yazdığı ayrıntılı kayıtları kapat
        }

        // ---------------------------------------------------------------
        //  Model ve aygıtlar
        // ---------------------------------------------------------------

        public void LoadModel(string path)
        {
            if (IsListening)
                throw new InvalidOperationException("Dinleme sürerken model değiştirilemez.");
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                throw new SpeechServiceException("Konuşma tanıma modeli bulunamadı. Modeli indirmek için depo klasöründe " +
                    "\"scripts\\model-indir.ps1\" betiğini çalıştırın veya \"Model Seç…\" ile model klasörünü gösterin.");
            if (!ModelLocator.IsValidModel(path))
                throw new SpeechServiceException("Seçilen klasör geçerli bir Vosk modeli değil (final.mdl dosyası yok):\n" + path);

            try
            {
                Model newModel = new Model(path);
                model?.Dispose();
                model = newModel;
                ModelPath = path;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is BadImageFormatException)
            {
                throw new SpeechServiceException("Vosk kütüphanesi yüklenemedi (libvosk.dll). Uygulamanın 64 bit çalıştığından emin olun.", ex);
            }
            catch (Exception ex)
            {
                throw new SpeechServiceException("Model yüklenemedi: " + ex.Message, ex);
            }
        }

        public IReadOnlyList<MicrophoneInfo> GetMicrophones()
        {
            var list = new List<MicrophoneInfo>();
            for (int i = 0; i < WaveIn.DeviceCount; i++)
                list.Add(new MicrophoneInfo(i, WaveIn.GetCapabilities(i).ProductName));
            return list;
        }

        // ---------------------------------------------------------------
        //  Mikrofondan dinleme
        // ---------------------------------------------------------------

        public void StartListening(int deviceNumber)
        {
            if (IsListening) return;
            if (!IsModelLoaded)
                throw new SpeechServiceException("Konuşma tanıma modeli yüklenmedi. Önce bir model seçin.");
            if (WaveIn.DeviceCount == 0)
                throw new SpeechServiceException("Mikrofon bulunamadı. Bir mikrofon bağlayın ve listeyi yenileyin.");
            if (deviceNumber < 0 || deviceNumber >= WaveIn.DeviceCount)
                throw new SpeechServiceException("Seçilen mikrofon artık bağlı değil. Mikrofon listesini yenileyin.");

            recognizer = new VoskRecognizer(model, SampleRate);
            waveIn = new WaveIn
            {
                DeviceNumber = deviceNumber,
                WaveFormat = new WaveFormat(SampleRate, 16, 1),
                BufferMilliseconds = 100
            };
            waveIn.DataAvailable += WaveIn_DataAvailable;
            waveIn.RecordingStopped += WaveIn_RecordingStopped;

            try
            {
                waveIn.StartRecording();
            }
            catch (MmException ex)
            {
                ReleaseRecording();
                throw new SpeechServiceException(DescribeMicrophoneError(ex), ex);
            }

            listeningStartedAt = DateTime.Now;
            anySoundReceived = false;
            silenceWarningSent = false;
            IsListening = true;
            ListeningChanged?.Invoke(this, EventArgs.Empty);
        }

        public void StopListening()
        {
            if (!IsListening || waveIn == null) return;
            waveIn.StopRecording(); // Kalan ses işlenir, ardından RecordingStopped tetiklenir
        }

        /// <summary>Mikrofondan her ~100 ms'de bir ses parçası gelir (arka plan iş parçacığında).</summary>
        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            float level = PeakLevel(e.Buffer, e.BytesRecorded);
            LevelChanged?.Invoke(this, new AudioLevelEventArgs(level));
            CheckSilence(level);

            lock (recognizerLock)
            {
                if (recognizer == null) return;

                if (recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                    RaiseFinal(ReadJsonField(recognizer.Result(), "text"), TranscriptSource.Mikrofon);
                else
                    PartialResult?.Invoke(this, new PartialResultEventArgs(ReadJsonField(recognizer.PartialResult(), "partial")));
            }
        }

        private void WaveIn_RecordingStopped(object sender, StoppedEventArgs e)
        {
            lock (recognizerLock)
            {
                if (recognizer != null)
                    RaiseFinal(ReadJsonField(recognizer.FinalResult(), "text"), TranscriptSource.Mikrofon);
            }

            ReleaseRecording();
            IsListening = false;
            PartialResult?.Invoke(this, new PartialResultEventArgs(string.Empty));
            ListeningChanged?.Invoke(this, EventArgs.Empty);

            if (e.Exception != null)
                ErrorOccurred?.Invoke(this, new SpeechErrorEventArgs("Mikrofon bağlantısı kesildi: " + e.Exception.Message));
        }

        /// <summary>
        /// Windows'ta masaüstü uygulamalarının mikrofona erişimi kapalıysa kayıt hata vermeden
        /// yalnızca sessizlik gelir. Bu durumda kullanıcıya bir kez anlaşılır bir uyarı gönderilir.
        /// </summary>
        private void CheckSilence(float level)
        {
            if (level > 0f) anySoundReceived = true;
            if (anySoundReceived || silenceWarningSent) return;
            if (DateTime.Now - listeningStartedAt < SilenceWarningAfter) return;

            silenceWarningSent = true;
            ErrorOccurred?.Invoke(this, new SpeechErrorEventArgs(
                "Mikrofondan hiç ses gelmiyor. Mikrofonun sessize alınmadığını ve " +
                "Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünde \"Masaüstü uygulamalarının mikrofona erişmesine izin ver\" " +
                "seçeneğinin açık olduğunu kontrol edin."));
        }

        // ---------------------------------------------------------------
        //  Dosyadan tanıma
        // ---------------------------------------------------------------

        public Task<IReadOnlyList<TranscriptEntry>> RecognizeFileAsync(string path)
        {
            if (!IsModelLoaded)
                throw new SpeechServiceException("Konuşma tanıma modeli yüklenmedi. Önce bir model seçin.");
            if (!File.Exists(path))
                throw new SpeechServiceException("Ses dosyası bulunamadı: " + path);

            // Ağır iş arka planda yapılır; arayüz donmaz
            return Task.Run<IReadOnlyList<TranscriptEntry>>(() =>
            {
                var results = new List<TranscriptEntry>();
                try
                {
                    using (var reader = new WaveFileReader(path))
                    {
                        ISampleProvider samples = reader.ToSampleProvider();
                        if (samples.WaveFormat.Channels == 2)
                            samples = new StereoToMonoSampleProvider(samples);
                        else if (samples.WaveFormat.Channels != 1)
                            throw new SpeechServiceException("Yalnızca mono veya stereo WAV dosyaları desteklenir.");
                        if (samples.WaveFormat.SampleRate != SampleRate)
                            samples = new WdlResamplingSampleProvider(samples, SampleRate);

                        IWaveProvider pcm16 = new SampleToWaveProvider16(samples);
                        using (var fileRecognizer = new VoskRecognizer(model, SampleRate))
                        {
                            byte[] buffer = new byte[SampleRate]; // ~0,5 saniyelik parça
                            int read;
                            while ((read = pcm16.Read(buffer.AsSpan())) > 0)
                            {
                                if (fileRecognizer.AcceptWaveform(buffer, read))
                                    AddResult(results, ReadJsonField(fileRecognizer.Result(), "text"));
                            }
                            AddResult(results, ReadJsonField(fileRecognizer.FinalResult(), "text"));
                        }
                    }
                }
                catch (FormatException ex)
                {
                    throw new SpeechServiceException("Dosya geçerli bir WAV dosyası değil: " + ex.Message, ex);
                }
                catch (IOException ex)
                {
                    throw new SpeechServiceException("Dosya okunamadı: " + ex.Message, ex);
                }

                foreach (TranscriptEntry entry in results)
                    FinalResult?.Invoke(this, new TranscriptEventArgs(entry));
                return results;
            });
        }

        private static void AddResult(List<TranscriptEntry> results, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
                results.Add(new TranscriptEntry(DateTime.Now, TranscriptSource.Dosya, text.Trim()));
        }

        // ---------------------------------------------------------------
        //  Yardımcılar
        // ---------------------------------------------------------------

        private void RaiseFinal(string text, TranscriptSource source)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            FinalResult?.Invoke(this, new TranscriptEventArgs(new TranscriptEntry(DateTime.Now, source, text.Trim())));
        }

        /// <summary>Vosk sonuçları JSON'dur, ör. {"text" : "merhaba dünya"}. İstenen alanı okur.</summary>
        private static string ReadJsonField(string json, string field)
        {
            if (string.IsNullOrEmpty(json)) return string.Empty;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    return doc.RootElement.TryGetProperty(field, out JsonElement value) ? value.GetString() ?? "" : "";
                }
            }
            catch (JsonException)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 16 bit PCM ses parçasının düzeyini 0..1 aralığında döndürür. İnsan kulağı sesi
        /// logaritmik algıladığı için desibel ölçeği kullanılır: -60 dB ve altı 0, 0 dB ise 1 olur.
        /// Böylece normal konuşma da göstergede belirgin şekilde görünür.
        /// </summary>
        private static float PeakLevel(byte[] buffer, int count)
        {
            int peak = 0;
            for (int i = 0; i + 1 < count; i += 2)
            {
                int sample = Math.Abs((int)BitConverter.ToInt16(buffer, i));
                if (sample > peak) peak = sample;
            }
            if (peak == 0) return 0f;

            double decibels = 20 * Math.Log10(peak / 32768.0);
            return (float)Math.Clamp((decibels + 60) / 60, 0, 1);
        }

        private static string DescribeMicrophoneError(MmException ex)
        {
            switch (ex.Result)
            {
                case MmResult.AlreadyAllocated:
                    return "Mikrofon başka bir uygulama tarafından kullanılıyor.";
                case MmResult.BadDeviceId:
                case MmResult.NoDriver:
                    return "Seçilen mikrofon bulunamadı veya sürücüsü yüklü değil.";
                default:
                    return "Mikrofon açılamadı (" + ex.Result + "). Mikrofonun bağlı ve Windows gizlilik ayarlarında izinli olduğunu kontrol edin.";
            }
        }

        private void ReleaseRecording()
        {
            if (waveIn != null)
            {
                waveIn.DataAvailable -= WaveIn_DataAvailable;
                waveIn.RecordingStopped -= WaveIn_RecordingStopped;
                waveIn.Dispose();
                waveIn = null;
            }
            lock (recognizerLock)
            {
                recognizer?.Dispose();
                recognizer = null;
            }
        }

        public void Dispose()
        {
            if (waveIn != null)
            {
                try { waveIn.StopRecording(); } catch (MmException) { }
            }
            ReleaseRecording();
            model?.Dispose();
            model = null;
        }
    }
}
