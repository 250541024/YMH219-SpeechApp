using System;

namespace SpeechApp.Models
{
    /// <summary>
    /// Okunan metindeki bir kelimenin konumu ve sesteki başlangıç zamanı.
    /// Okuma sırasında o anki kelimeyi vurgulamak için kullanılır.
    /// </summary>
    public sealed class WordBoundary
    {
        public TimeSpan StartTime { get; }
        public int TextIndex { get; }
        public int Length { get; }

        public WordBoundary(TimeSpan startTime, int textIndex, int length)
        {
            StartTime = startTime;
            TextIndex = textIndex;
            Length = length;
        }
    }
}
