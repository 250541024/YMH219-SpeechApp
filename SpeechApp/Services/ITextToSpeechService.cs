using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SpeechApp.Models;

namespace SpeechApp.Services
{
    /// <summary>
    /// Metni sesli okuyan servislerin sözleşmesi. Form bu arayüze bağımlıdır;
    /// farklı bir ses motoru eklemek için yalnızca yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface ITextToSpeechService : IDisposable
    {
        TtsState State { get; }

        /// <summary>Çalınan sesin şu anki konumu.</summary>
        TimeSpan Position { get; }

        /// <summary>Çalınan sesin toplam süresi.</summary>
        TimeSpan Duration { get; }

        /// <summary>Ses düzeyi (0.0 - 1.0). Okuma sırasında da değiştirilebilir.</summary>
        float Volume { get; set; }

        event EventHandler StateChanged;
        event EventHandler<SpeechErrorEventArgs> ErrorOccurred;

        IReadOnlyList<VoiceOption> GetVoices();

        /// <summary>Metni seçilen ses ve hızla okumaya başlar. Önceki okuma durdurulur.</summary>
        Task SpeakAsync(string text, VoiceOption voice, double rate);

        /// <summary>
        /// Metni çalmadan sese dönüştürür ve WAV dosyası olarak kaydeder.
        /// Devam eden bir okumayı etkilemez.
        /// </summary>
        Task SaveToWavAsync(string text, VoiceOption voice, double rate, string path);

        void Pause();
        void Resume();
        void Stop();

        /// <summary>Şu anda okunan kelime; bilinmiyorsa null.</summary>
        WordBoundary GetCurrentWord();
    }
}
