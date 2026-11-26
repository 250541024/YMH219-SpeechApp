using System;

namespace SpeechApp.Services
{
    /// <summary>
    /// Konuşma servislerinde (ses sentezi, mikrofon, tanıma modeli) oluşan hata.
    /// Message özelliği kullanıcıya doğrudan gösterilebilecek anlaşılır bir Türkçe açıklamadır.
    /// </summary>
    public class SpeechServiceException : Exception
    {
        public SpeechServiceException(string message) : base(message)
        {
        }

        public SpeechServiceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
