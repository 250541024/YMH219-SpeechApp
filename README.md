# Speech-to-Text ve Text-to-Speech Uygulaması

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi 4**

C# ve Windows Forms ile yazılmış, ses ile metin arasında **çift yönlü dönüşüm** yapan bir masaüstü uygulaması:

- **Metinden sese (Text-to-Speech):** yazılan metni Windows'un Türkçe sesiyle okur. Okunan kelime ekranda canlı vurgulanır.
- **Sesten metne (Speech-to-Text):** mikrofondan alınan Türkçe konuşmayı **çevrimdışı** (internet gerektirmeden) metne çevirir.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Sesli okuma:** başlıkta "SESLİ OKUNUYOR" göstergesi var, o an okunan kelime ("toplantısı") sarıyla vurgulanmış, ilerleme ve süre gösteriliyor.

![Sesli okuma](docs/screenshots/01-sesli-okuma.png)

**Mikrofondan dinleme:** başlıkta "DİNLENİYOR" göstergesi, ses düzeyi çubuğu ve zaman damgalı sonuç listesi

![Dinleme](docs/screenshots/02-dinleme.png)

**WAV dosyasından tanıma ve metni .txt olarak kaydetme**

![Dosyadan tanıma ve kaydetme](docs/screenshots/03-dosyadan-tanima-ve-kaydetme.png)

**Hata bildirimi:** geçersiz model klasörü seçildiğinde anlaşılır bir mesaj çıkar ve önceki model kullanılmaya devam eder.

![Hata mesajı](docs/screenshots/04-hata-mesaji.png)

Kaydedilen dosyanın örneği: [`docs/ornek-tanima-ciktisi.txt`](docs/ornek-tanima-ciktisi.txt)

## Kullanılan Teknolojiler ve NuGet Paketleri

| Teknoloji / Paket | Sürüm | Kullanım yeri |
|---|---|---|
| C#, .NET 10 (`net10.0-windows10.0.19041.0`) | | Dil ve çalışma ortamı (Windows 10 SDK hedefi WinRT API'lerine erişim sağlar) |
| Windows Forms | | Arayüz |
| `Windows.Media.SpeechSynthesis` (Windows yerleşik API) | | Metni sese çevirme, kelime sınırı bilgisi |
| [**Vosk**](https://www.nuget.org/packages/Vosk) (NuGet) | 0.3.38 | Çevrimdışı konuşma tanıma motoru |
| [**NAudio**](https://www.nuget.org/packages/NAudio) (NuGet) | 3.3.0 | Mikrofondan ses alma (`WaveIn`), sesi çalma (`WaveOut`), WAV okuma ve yeniden örnekleme |
| Vosk Türkçe modeli `vosk-model-small-tr-0.3` | | Türkçe dil ve akustik model (~35 MB, Apache 2.0) |

**Neden bu kütüphaneler?** .NET'in eski `System.Speech` kütüphanesi bu bilgisayarda yalnızca İngilizce bir okuma sesi buluyor ve **hiç konuşma tanıyıcı** bulamıyor. Windows'un yerleşik konuşma tanıması da Türkçeyi desteklemiyor. Bu yüzden:

- Okuma için Windows'un yeni (OneCore) Türkçe sesine erişen `Windows.Media.SpeechSynthesis` kullanıldı.
- Tanıma için Türkçe modeli olan, internetsiz çalışan **Vosk** seçildi.

## Kurulum ve Çalıştırma

Gereken: Windows 10/11, Visual Studio 2026 ve ".NET masaüstü geliştirme" iş yükü (.NET 10 SDK).

1. Depoyu klonlayın:
   ```powershell
   git clone https://github.com/250541024/YMH219-SpeechApp.git
   ```
2. **Türkçe konuşma tanıma modelini indirin.** Model ~35 MB olduğu için depoya konmadı. Depo klasöründe şu komutu çalıştırın:
   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\model-indir.ps1
   ```
   Betik modeli `models\vosk-model-small-tr-0.3` klasörüne indirip açar. Elle indirmek isterseniz: [alphacephei.com/vosk/models](https://alphacephei.com/vosk/models) → `vosk-model-small-tr-0.3.zip` → `models` klasörüne açın.
3. `SpeechApp.sln` dosyasını Visual Studio ile açıp **F5**'e basın. NuGet paketleri ilk derlemede otomatik indirilir.

Uygulama açılınca modeli kendisi bulur ve yükler. Model başka bir yerdeyse **Model Seç…** ile klasörü gösterebilirsiniz.

> Okuma için bir Türkçe ses gerekir (Windows'un Türkçe sürümünde "Microsoft Tolga" hazır gelir). Yoksa *Ayarlar → Saat ve dil → Konuşma → Ses ekle* bölümünden eklenebilir; uygulama yüklü tüm sesleri listeler.

## Kullanım

### Metinden Sese

1. Sol taraftaki kutuya metni yazın, yapıştırın veya **Metin dosyası aç (.txt)…** ile bir dosyadan yükleyin (en fazla 5000 karakter). Eski Not Defteri ile kaydedilmiş Türkçe (Windows-1254) dosyalar da doğru açılır.
2. **Ses**, **Okuma hızı** (0,5x - 2,0x) ve **Ses düzeyi** ayarlarını seçin.
3. **▶ Oku** ile (veya metin kutusundayken **Ctrl+Enter** ile) okumayı başlatın. **❚❚ Duraklat** ile duraklatıp **▶ Devam Et** ile kaldığınız yerden sürdürün. **■ Durdur** okumayı bitirir, **Temizle** metni siler.
4. **Sesi .wav olarak kaydet…** metni seçili ses ve hızla, çalmadan bir WAV dosyasına kaydeder.

### Sesten Metne

1. **Mikrofon** listesinden mikrofonunuzu seçin.
2. **● Dinlemeye Başla**'ya basıp konuşun. Konuşurken ara sonuç gri yazıyla görünür. Cümle bitince metin alanına ve zaman damgalı listeye eklenir.
3. **■ Durdur** ile dinlemeyi bitirin.
4. Mikrofon yoksa **Dosyadan Tanı (.wav)…** ile kayıtlı bir ses dosyasını metne çevirebilirsiniz.
5. **Metni Kaydet (.txt)…** tanınan metni ve zaman damgalı listeyi kaydeder. **◀ Okuma Alanına Aktar** tanınan metni sol tarafa aktarır, böylece aynı metin sesli okunabilir.

## Temel Özellikler

### Föydeki asgari gereksinimler

| Gereksinim | Uygulamadaki karşılığı |
|---|---|
| Text-to-Speech bölümünde TextBox/RichTextBox içindeki metin okutulabilmeli | Sol taraftaki `RichTextBox` + **Oku** |
| Başlat, Duraklat/Durdur ve Temizle işlevleri | **Oku**, **Duraklat / Devam Et**, **Durdur**, **Temizle** (her iki bölümde de Temizle var) |
| Mikrofondan alınan konuşma metin alanına aktarılmalı | **Dinlemeye Başla** → tanınan cümleler "Tanınan metin" alanına eklenir |
| Mikrofon veya konuşma servisine erişilemediğinde anlaşılır hata mesajı | Model bulunamadı/geçersiz, Vosk kütüphanesi yüklenemedi, mikrofon yok / meşgul / çıkarıldı, **mikrofondan hiç ses gelmiyor** (Windows gizlilik ayarı), okuma sesi yok, ses çıkışı açılamadı durumlarında Türkçe açıklama gösterilir; uygulama kapanmaz |
| Arayüzde hangi işlemin aktif olduğu açıkça gösterilmeli | Başlıktaki renkli gösterge: **HAZIR** (gri), **SESLİ OKUNUYOR** (mavi), **OKUMA DURAKLATILDI** (turuncu), **DİNLENİYOR** (kırmızı), **DOSYA TANINIYOR** (mor), ikisi birlikteyse **DİNLENİYOR + OKUNUYOR** |

### İsteğe bağlı geliştirmeler (föyde önerilen)

- **Ses hızı veya ses seçimi:** yüklü tüm sesler listelenir, Türkçe ses otomatik seçilir. Hız ve ses düzeyi ayarlanabilir; ses düzeyi okuma sırasında da değişir.
- **Dönüştürülen metni .txt dosyasına kaydetme:** `TranscriptExporter`, UTF-8.
- **Konuşma tanıma sonucunu zaman damgasıyla listeleme:** `ListView` sütunları Saat, Kaynak (Mikrofon/Dosya) ve Tanınan ifade.

### Ek özellikler

- Okunan **kelimenin canlı vurgulanması** (WinRT kelime sınırı bilgisi + çalma konumu) ve ilerleme çubuğu
- Okunan metni **WAV dosyası olarak kaydetme** (`SaveToWavAsync`). Ayrı bir sentezleyici kullanıldığı için o anda devam eden okuma etkilenmez.
- **Desibel ölçekli mikrofon ses düzeyi göstergesi**
- **WAV dosyasından tanıma:** mikrofon yokken de kullanılabilir. Stereo ve farklı örnekleme hızlı dosyalar otomatik 16 kHz mono'ya çevrilir.
- Tanınan metin okunabilirlik için cümle biçimine getirilir: ilk harf büyük (Türkçe kurallarıyla), sonunda nokta.
- Tanınan metni tek tıkla okuma alanına aktarma (sesten metne → metinden sese)

## Proje Yapısı

```
YMH219-SpeechApp/
├── SpeechApp.sln
├── scripts/
│   └── model-indir.ps1                 Vosk Türkçe modelini indirir
├── models/                             (git'e eklenmez) Vosk modeli buraya iner
├── docs/                               Ekran görüntüleri, örnek çıktı
└── SpeechApp/
    ├── Program.cs
    ├── MainForm.cs                     Arayüz: servisleri kullanır, olaylara abone olur
    ├── MainForm.Designer.cs
    ├── Models/
    │   ├── TtsState.cs                 Okuma durumu (enum)
    │   ├── VoiceOption.cs              Okuma sesi
    │   ├── WordBoundary.cs             Kelimenin metindeki yeri ve sesteki zamanı
    │   ├── MicrophoneInfo.cs           Mikrofon aygıtı
    │   └── TranscriptEntry.cs          Tanınan ifade + zaman + kaynak
    └── Services/
        ├── ITextToSpeechService.cs     Metin okuma arayüzü
        ├── WindowsTextToSpeechService.cs   WinRT sentez + NAudio çalma
        ├── ISpeechToTextService.cs     Konuşma tanıma arayüzü
        ├── VoskSpeechToTextService.cs  Vosk + NAudio mikrofon/dosya tanıma
        ├── ModelLocator.cs             Varsayılan model klasörünü bulur
        ├── TranscriptExporter.cs       .txt kaydı
        ├── TextFileReader.cs           .txt yükleme (UTF-8 / Windows-1254 otomatik)
        ├── RecognitionEventArgs.cs     Olay argümanları
        ├── SpeechErrorEventArgs.cs
        └── SpeechServiceException.cs   Anlaşılır hata istisnası
```

## Kullanılan OOP Kavramları

| Kavram | Koddaki örneği |
|---|---|
| **Arayüz (interface) ve gevşek bağlılık** | Form somut sınıflara değil `ITextToSpeechService` ve `ISpeechToTextService` arayüzlerine bağlıdır. Örneğin bir bulut tanıma servisi, formu değiştirmeden yeni bir sınıfla eklenebilir. |
| **Kapsülleme** | NAudio/Vosk/WinRT ayrıntıları servis sınıflarının içinde `private` alanlardadır. Form yalnızca `SpeakAsync`, `Pause`, `StartListening` gibi metotları görür. `State` ve `IsListening` dışarıdan değiştirilemez. |
| **Olay (event) ve özel EventArgs** | `StateChanged`, `PartialResult`, `FinalResult`, `LevelChanged`, `ListeningChanged`, `ErrorOccurred` |
| **Enum** | `TtsState`, `TranscriptSource` |
| **Değiştirilemez model sınıfları** | `TranscriptEntry`, `WordBoundary`, `VoiceOption`, `MicrophoneInfo` |
| **Özel istisna** | `SpeechServiceException`: teknik hatalar (`MmException`, `DllNotFoundException` vb.) bununla kullanıcıya uygun mesaja çevrilir. |
| **Kaynak yönetimi** | `IDisposable`: servisler mikrofonu, ses çıkışını, Vosk modelini ve tanıyıcıyı serbest bırakır. `using` blokları kullanılır. |
| **Asenkron programlama** | `async/await` ile sentez ve dosyadan tanıma (`Task.Run`) arayüzü dondurmaz. |
| **İş parçacığı güvenliği** | Mikrofon verisi arka plan iş parçacığında gelir. Tanıyıcıya erişim `lock` ile korunur, arayüz `BeginInvoke` ile güncellenir. Eski okumadan gelen geç olaylar `operationId` ile yok sayılır. |
| **Statik yardımcı sınıflar** | `ModelLocator`, `TranscriptExporter` |

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca Windows'ta çalışır (Windows Forms ve WinRT konuşma API'si).
- Küçük Türkçe Vosk modeli hızlı ve hafiftir ancak doğruluğu sınırlıdır. Sonuçlar noktalamasızdır (uygulama yalnızca cümle başını büyütüp sona nokta ekler), bazı kelimeler yanlış tanınabilir (örnek çıktıda "nesneler" → "nesnel"). Daha büyük bir model "Model Seç…" ile kullanılabilir.
- Mikrofon ortamdaki tüm sesleri dinler. Gürültülü ortamda veya başka biri konuşurken istenmeyen ifadeler de tanınabilir.
- Windows'ta *Ayarlar → Gizlilik ve güvenlik → Mikrofon → Masaüstü uygulamalarının erişmesine izin ver* kapalıysa kayıt hata vermeden sessizlik döndürür. Uygulama bu durumu 4 saniye sonra fark edip kullanıcıyı uyarır.
- Dosyadan tanıma yalnızca WAV dosyalarını destekler.
- Okunan kelimenin vurgulanması, metin okuma sırasında değiştirilemediği için (okurken metin kutusu salt okunurdur) doğru konumda kalır.
- Olası geliştirmeler: konuşma sırasında noktalama tahmini, MP3 desteği, tanınan metnin otomatik okunması (sesli asistan).
