using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SpeechApp.Models;

namespace SpeechApp.Services
{
    /// <summary>
    /// Tanınan metni ve zaman damgalı sonuç listesini UTF-8 .txt dosyasına yazar.
    /// Dosya hataları (IOException, UnauthorizedAccessException) çağırana iletilir.
    /// </summary>
    public static class TranscriptExporter
    {
        public static void Save(string path, string text, IEnumerable<TranscriptEntry> entries)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Dosya yolu boş olamaz.", nameof(path));

            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("# Konuşmadan Metne - Tanınan Metin");
                writer.WriteLine("# Kaydedilme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine();
                writer.WriteLine((text ?? string.Empty).Trim());
                writer.WriteLine();
                writer.WriteLine("# Zaman damgalı sonuçlar");
                writer.WriteLine(new string('-', 60));
                foreach (TranscriptEntry entry in entries ?? Array.Empty<TranscriptEntry>())
                    writer.WriteLine(entry.ToString());
            }
        }
    }
}
