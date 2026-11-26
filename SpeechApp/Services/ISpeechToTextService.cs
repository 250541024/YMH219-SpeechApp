using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SpeechApp.Models;

namespace SpeechApp.Services
{
    /// <summary>
    /// Sesi metne çeviren servislerin sözleşmesi. Form yalnızca bu arayüzü kullanır;
    /// başka bir tanıma motoru (ör. bulut servisi) yeni bir sınıfla eklenebilir.
    /// </summary>
    public interface ISpeechToTextService : IDisposable
    {
        bool IsModelLoaded { get; }
        string ModelPath { get; }
        bool IsListening { get; }

        /// <summary>Konuşma sürerken gelen ara sonuç (cümle bitmeden).</summary>
        event EventHandler<PartialResultEventArgs> PartialResult;

        /// <summary>Kesinleşmiş bir cümle/ifade tanındığında.</summary>
        event EventHandler<TranscriptEventArgs> FinalResult;

        /// <summary>Mikrofon ses düzeyi değiştiğinde (ses göstergesi için).</summary>
        event EventHandler<AudioLevelEventArgs> LevelChanged;

        /// <summary>Dinleme başladığında veya durduğunda.</summary>
        event EventHandler ListeningChanged;

        /// <summary>Dinleme sürerken bir hata oluştuğunda (ör. mikrofon çıkarıldı).</summary>
        event EventHandler<SpeechErrorEventArgs> ErrorOccurred;

        IReadOnlyList<MicrophoneInfo> GetMicrophones();

        /// <summary>Tanıma modelini yükler. Model bulunamazsa SpeechServiceException fırlatır.</summary>
        void LoadModel(string path);

        /// <summary>Seçilen mikrofondan dinlemeye başlar.</summary>
        void StartListening(int deviceNumber);

        /// <summary>Dinlemeyi durdurur; son cümle de FinalResult olarak gönderilir.</summary>
        void StopListening();

        /// <summary>Bir WAV dosyasındaki konuşmayı metne çevirir (mikrofon yokken de kullanılabilir).</summary>
        Task<IReadOnlyList<TranscriptEntry>> RecognizeFileAsync(string path);
    }
}
