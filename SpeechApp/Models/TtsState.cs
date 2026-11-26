namespace SpeechApp.Models
{
    /// <summary>Metin okuma (Text-to-Speech) işleminin durumu.</summary>
    public enum TtsState
    {
        /// <summary>Okuma yok.</summary>
        Idle,

        /// <summary>Metin sese dönüştürülüyor (kısa bir hazırlık aşaması).</summary>
        Synthesizing,

        /// <summary>Ses çalınıyor.</summary>
        Speaking,

        /// <summary>Okuma duraklatıldı, kaldığı yerden devam edebilir.</summary>
        Paused
    }
}
