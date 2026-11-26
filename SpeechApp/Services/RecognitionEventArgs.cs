using System;
using SpeechApp.Models;

namespace SpeechApp.Services
{
    /// <summary>Konuşma sürerken oluşan, henüz kesinleşmemiş ara sonuç.</summary>
    public class PartialResultEventArgs : EventArgs
    {
        public string Text { get; }

        public PartialResultEventArgs(string text)
        {
            Text = text ?? string.Empty;
        }
    }

    /// <summary>Kesinleşmiş bir tanıma sonucu.</summary>
    public class TranscriptEventArgs : EventArgs
    {
        public TranscriptEntry Entry { get; }

        public TranscriptEventArgs(TranscriptEntry entry)
        {
            Entry = entry ?? throw new ArgumentNullException(nameof(entry));
        }
    }

    /// <summary>Mikrofondan gelen sesin anlık düzeyi (0.0 - 1.0).</summary>
    public class AudioLevelEventArgs : EventArgs
    {
        public float Level { get; }

        public AudioLevelEventArgs(float level)
        {
            Level = level;
        }
    }
}
