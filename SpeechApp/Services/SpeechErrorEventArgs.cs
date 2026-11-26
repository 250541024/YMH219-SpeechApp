using System;

namespace SpeechApp.Services
{
    /// <summary>Bir işlem sürerken (ör. çalma veya dinleme sırasında) oluşan hatayı taşır.</summary>
    public class SpeechErrorEventArgs : EventArgs
    {
        public string Message { get; }

        public SpeechErrorEventArgs(string message)
        {
            Message = message;
        }
    }
}
