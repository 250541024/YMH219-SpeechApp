using System;
using System.IO;
using System.Text;

namespace SpeechApp.Services
{
    /// <summary>
    /// Okunacak metni .txt dosyasından yükler. Dosya UTF-8 değilse (ör. eski Not Defteri ile
    /// Türkçe kaydedilmiş, Windows-1254 kodlu dosyalar) "ş, ğ, ı" gibi harfler bozuk görünür;
    /// bu durum fark edilip dosya Türkçe kod sayfasıyla yeniden okunur.
    /// </summary>
    public static class TextFileReader
    {
        static TextFileReader()
        {
            // .NET'te Windows-1254 gibi eski kod sayfaları ayrıca kaydedilmelidir
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static string Read(string path)
        {
            byte[] data;
            try
            {
                data = File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new SpeechServiceException("Dosya okunamadı: " + ex.Message, ex);
            }

            // Hatalı bayt görünce istisna fırlatan katı UTF-8 çözücü
            var strictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
            try
            {
                string text = strictUtf8.GetString(data);
                return text.TrimStart('﻿'); // BOM varsa at
            }
            catch (DecoderFallbackException)
            {
                // UTF-8 değil: Türkçe Windows kod sayfası (1254) ile oku
                return Encoding.GetEncoding(1254).GetString(data);
            }
        }
    }
}
