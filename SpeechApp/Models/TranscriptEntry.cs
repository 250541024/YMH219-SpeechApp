using System;

namespace SpeechApp.Models
{
    /// <summary>Tanınan sesin nereden geldiği.</summary>
    public enum TranscriptSource
    {
        Mikrofon,
        Dosya
    }

    /// <summary>
    /// Konuşma tanımanın ürettiği tek bir cümle/ifade ve zamanı (değiştirilemez).
    /// </summary>
    public sealed class TranscriptEntry
    {
        public DateTime Time { get; }
        public TranscriptSource Source { get; }
        public string Text { get; }

        public TranscriptEntry(DateTime time, TranscriptSource source, string text)
        {
            Time = time;
            Source = source;
            Text = text ?? string.Empty;
        }

        public override string ToString() => "[" + Time.ToString("HH:mm:ss") + "] (" + Source + ") " + Text;
    }
}
