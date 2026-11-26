using System;
using System.IO;

namespace SpeechApp.Services
{
    /// <summary>
    /// Vosk modelinin varsayılan konumunu bulur. Uygulama Visual Studio'dan çalıştırıldığında
    /// exe "bin\Debug\..." içinde olduğu için, depo kökündeki "models" klasörüne ulaşana kadar
    /// üst klasörlere doğru aranır.
    /// </summary>
    public static class ModelLocator
    {
        public const string DefaultModelName = "vosk-model-small-tr-0.3";

        /// <summary>Bulunan model klasörü; bulunamazsa null.</summary>
        public static string FindDefaultModel()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "models", DefaultModelName);
                if (IsValidModel(candidate))
                    return candidate;
                dir = dir.Parent;
            }
            return null;
        }

        /// <summary>Klasör bir Vosk modeli mi? (akustik model dosyası kökte veya "am" klasöründe olur)</summary>
        public static bool IsValidModel(string path)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                   (File.Exists(Path.Combine(path, "final.mdl")) || File.Exists(Path.Combine(path, "am", "final.mdl")));
        }
    }
}
