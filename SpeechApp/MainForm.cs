using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using SpeechApp.Models;
using SpeechApp.Services;

namespace SpeechApp
{
    /// <summary>
    /// Ana pencere. Ses işlemlerini servis sınıfları yapar (ITextToSpeechService);
    /// form kullanıcı girişlerini servislere iletir ve servislerin olaylarına (event)
    /// abone olarak arayüzü günceller.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color IdleColor = Color.FromArgb(100, 116, 139);
        private static readonly Color SpeakingColor = Color.FromArgb(37, 99, 235);
        private static readonly Color PausedColor = Color.FromArgb(217, 119, 6);
        private static readonly Color HighlightColor = Color.FromArgb(253, 224, 71);
        private static readonly Color ListeningColor = Color.FromArgb(220, 38, 38);
        private static readonly Color FileColor = Color.FromArgb(126, 34, 206);
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        private readonly ITextToSpeechService tts;
        private readonly ISpeechToTextService stt = new VoskSpeechToTextService();
        private readonly List<TranscriptEntry> transcript = new List<TranscriptEntry>();
        private bool recognizingFile;

        // Okunmakta olan metin ve vurgulanan kelime (kelime vurgulama için)
        private string spokenText;
        private WordBoundary highlightedWord;

        public MainForm()
        {
            InitializeComponent();

            try
            {
                tts = new WindowsTextToSpeechService();
                tts.StateChanged += Tts_StateChanged;
                tts.ErrorOccurred += Tts_ErrorOccurred;
                LoadVoices();
            }
            catch (SpeechServiceException ex)
            {
                tts = null;
                grpTts.Enabled = false;
                lblTtsProgress.Text = ex.Message;
            }

            UpdateTtsCharCount();
            rtbTts.MaxLength = WindowsTextToSpeechService.MaxTextLength;
            rtbTts.KeyDown += RtbTts_KeyDown;
            UpdateTtsUi();

            stt.PartialResult += Stt_PartialResult;
            stt.FinalResult += Stt_FinalResult;
            stt.LevelChanged += Stt_LevelChanged;
            stt.ListeningChanged += Stt_ListeningChanged;
            stt.ErrorOccurred += Stt_ErrorOccurred;
            LoadMicrophones();
            UpdateSttUi();
        }

        /// <summary>Pencere görününce varsayılan modeli yükle (birkaç saniye sürebilir).</summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            string path = ModelLocator.FindDefaultModel();
            if (path == null)
            {
                lblModelPath.Text = "Bulunamadı: \"scripts\\model-indir.ps1\" ile indirin veya \"Model Seç…\"";
                lblModelPath.ForeColor = ListeningColor;
                UpdateSttUi();
                return;
            }
            LoadModel(path);
        }

        // ---------------------------------------------------------------
        //  Metinden sese (Text-to-Speech)
        // ---------------------------------------------------------------

        private void LoadVoices()
        {
            IReadOnlyList<VoiceOption> voices = tts.GetVoices();
            cmbVoice.Items.Clear();
            foreach (VoiceOption voice in voices)
                cmbVoice.Items.Add(voice);

            if (voices.Count == 0)
            {
                lblTtsProgress.Text = "Bu bilgisayarda yüklü bir okuma sesi yok. Ayarlar > Saat ve dil > Konuşma bölümünden ses ekleyin.";
                return;
            }

            // Türkçe ses varsa onu seç
            VoiceOption turkish = voices.FirstOrDefault(v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase));
            cmbVoice.SelectedItem = turkish ?? voices[0];
        }

        /// <summary>Ctrl+Enter: metin kutusundan çıkmadan okumayı başlatır (Enter tek başına yeni satırdır).</summary>
        private void RtbTts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Kutuya yeni satır eklenmesin
                if (btnSpeak.Enabled)
                    btnSpeak.PerformClick();
            }
        }

        private async void BtnSpeak_Click(object sender, EventArgs e)
        {
            if (tts == null) return;

            // RichTextBox satır sonlarını "\n" olarak tutar; kelime konumları bu metne göre hesaplanır
            string text = rtbTts.Text;
            try
            {
                ClearHighlight();
                spokenText = text;
                await tts.SpeakAsync(text, cmbVoice.SelectedItem as VoiceOption, RateFromTrackBar());
                tsslStatus.Text = "Okuma başladı: " + (cmbVoice.SelectedItem?.ToString() ?? "varsayılan ses");
            }
            catch (ArgumentException ex)
            {
                ShowWarning(ex.Message);
                rtbTts.Focus();
            }
            catch (SpeechServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (tts == null) return;
            if (tts.State == TtsState.Speaking) tts.Pause();
            else if (tts.State == TtsState.Paused) tts.Resume();
        }

        private void BtnStopTts_Click(object sender, EventArgs e)
        {
            tts?.Stop();
            tsslStatus.Text = "Okuma durduruldu.";
        }

        private void BtnClearTts_Click(object sender, EventArgs e)
        {
            tts?.Stop();
            rtbTts.Clear();
            rtbTts.Focus();
        }

        /// <summary>Okunacak metni bir .txt dosyasından yükler (Türkçe ANSI dosyalar da doğru açılır).</summary>
        private void LnkOpenText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Okunacak metin dosyasını seçin";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string text = TextFileReader.Read(dialog.FileName).Replace("\r\n", "\n");
                    int max = WindowsTextToSpeechService.MaxTextLength;
                    if (text.Length > max)
                    {
                        text = text.Substring(0, max);
                        ShowWarning("Dosya " + max + " karakterden uzun olduğu için yalnızca ilk " + max + " karakter yüklendi.");
                    }

                    tts?.Stop();
                    rtbTts.Text = text;
                    tsslStatus.Text = "Metin yüklendi: " + System.IO.Path.GetFileName(dialog.FileName) + " (" + text.Length + " karakter)";
                }
                catch (SpeechServiceException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        /// <summary>Metni seçili ses ve hızla .wav dosyasına kaydeder (sesli okumadan bağımsız).</summary>
        private async void LnkSaveWav_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (tts == null) return;

            string text = rtbTts.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                ShowWarning("Kaydedilecek metin boş. Önce metin kutusuna bir metin yazın.");
                rtbTts.Focus();
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Sesi WAV dosyası olarak kaydet";
                dialog.Filter = "WAV ses dosyası (*.wav)|*.wav";
                dialog.FileName = "Okuma_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".wav";
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                lnkSaveWav.Enabled = false; // Kayıt bitmeden ikinci kez basılmasın
                tsslStatus.Text = "Ses dosyası hazırlanıyor…";
                try
                {
                    await tts.SaveToWavAsync(text, cmbVoice.SelectedItem as VoiceOption, RateFromTrackBar(), dialog.FileName);
                    tsslStatus.Text = "Ses dosyası kaydedildi: " + dialog.FileName;
                }
                catch (ArgumentException ex)
                {
                    ShowWarning(ex.Message);
                }
                catch (SpeechServiceException ex)
                {
                    ShowError(ex.Message);
                }
                finally
                {
                    lnkSaveWav.Enabled = true;
                }
            }
        }

        private void TrkRate_ValueChanged(object sender, EventArgs e)
        {
            lblRateValue.Text = RateFromTrackBar().ToString("0.0") + "x";
        }

        private void TrkVolume_ValueChanged(object sender, EventArgs e)
        {
            lblVolumeValue.Text = "%" + trkVolume.Value;
            if (tts != null) tts.Volume = trkVolume.Value / 100f; // Okuma sırasında da hemen uygulanır
        }

        private void RtbTts_TextChanged(object sender, EventArgs e)
        {
            UpdateTtsCharCount();
        }

        /// <summary>Metin kutusunun altında kelime sayısını ve karakter sınırını gösterir.</summary>
        private void UpdateTtsCharCount()
        {
            int words = rtbTts.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;
            lblTtsCharCount.Text = words + " kelime · " + rtbTts.TextLength + " / " + WindowsTextToSpeechService.MaxTextLength;
        }

        /// <summary>Hız çubuğu -5..+10 aralığındadır: 0,5x .. 2,0x (0 = normal hız).</summary>
        private double RateFromTrackBar() => 1.0 + trkRate.Value * 0.1;

        private void Tts_StateChanged(object sender, EventArgs e)
        {
            RunOnUi(UpdateTtsUi);
        }

        private void Tts_ErrorOccurred(object sender, SpeechErrorEventArgs e)
        {
            RunOnUi(() => ShowError(e.Message));
        }

        private void UpdateTtsUi()
        {
            TtsState state = tts?.State ?? TtsState.Idle;
            bool active = state != TtsState.Idle;

            SetButtonState(btnSpeak, tts != null && state == TtsState.Idle, SpeakingColor);
            btnPause.Enabled = state == TtsState.Speaking || state == TtsState.Paused;
            btnPause.Text = state == TtsState.Paused ? "▶  Devam Et" : "❚❚  Duraklat";
            btnStopTts.Enabled = active;
            cmbVoice.Enabled = !active;
            trkRate.Enabled = !active;
            rtbTts.ReadOnly = active; // Okurken metin değişirse kelime konumları kayar

            switch (state)
            {
                case TtsState.Synthesizing:
                    lblTtsProgress.Text = "Metin sese dönüştürülüyor…";
                    break;
                case TtsState.Idle:
                    ClearHighlight();
                    prgTts.Value = 0;
                    if (spokenText != null)
                        lblTtsProgress.Text = "Okuma tamamlandı veya durduruldu.";
                    break;
            }

            tmrUi.Enabled = active;
            UpdateActivityIndicator();
        }

        /// <summary>Okuma sürerken ilerleme çubuğunu ve vurgulanan kelimeyi günceller.</summary>
        private void TmrUi_Tick(object sender, EventArgs e)
        {
            if (tts == null || (tts.State != TtsState.Speaking && tts.State != TtsState.Paused))
                return;

            TimeSpan position = tts.Position;
            TimeSpan duration = tts.Duration;
            if (duration > TimeSpan.Zero)
                prgTts.Value = (int)Math.Clamp(position.TotalMilliseconds / duration.TotalMilliseconds * prgTts.Maximum, 0, prgTts.Maximum);

            WordBoundary word = tts.GetCurrentWord();
            string wordText = word != null && spokenText != null && word.TextIndex + word.Length <= spokenText.Length
                ? spokenText.Substring(word.TextIndex, word.Length)
                : "";

            string prefix = tts.State == TtsState.Paused ? "Duraklatıldı" : "Okunuyor";
            lblTtsProgress.Text = prefix + ": " + FormatTime(position) + " / " + FormatTime(duration) +
                                  (wordText.Length > 0 ? "    Kelime: \"" + wordText + "\"" : "");

            if (word != highlightedWord)
                Highlight(word);
        }

        private void Highlight(WordBoundary word)
        {
            ClearHighlight();
            if (word == null || rtbTts.Text != spokenText || word.TextIndex + word.Length > rtbTts.TextLength)
                return;

            rtbTts.Select(word.TextIndex, word.Length);
            rtbTts.SelectionBackColor = HighlightColor;
            rtbTts.Select(word.TextIndex, 0);
            highlightedWord = word;
        }

        private void ClearHighlight()
        {
            if (highlightedWord != null && highlightedWord.TextIndex + highlightedWord.Length <= rtbTts.TextLength)
            {
                rtbTts.Select(highlightedWord.TextIndex, highlightedWord.Length);
                rtbTts.SelectionBackColor = rtbTts.BackColor;
                rtbTts.Select(rtbTts.TextLength, 0);
            }
            highlightedWord = null;
        }

        // ---------------------------------------------------------------
        //  Sesten metne (Speech-to-Text)
        // ---------------------------------------------------------------

        private void LoadMicrophones()
        {
            cmbMic.Items.Clear();
            try
            {
                foreach (MicrophoneInfo mic in stt.GetMicrophones())
                    cmbMic.Items.Add(mic);
            }
            catch (Exception ex)
            {
                tsslStatus.Text = "Mikrofonlar listelenemedi: " + ex.Message;
            }

            if (cmbMic.Items.Count > 0)
                cmbMic.SelectedIndex = 0;
            else
                tsslStatus.Text = "Mikrofon bulunamadı. Bir mikrofon bağlayıp \"Listeyi Yenile\"ye basın.";
            UpdateSttUi();
        }

        private void LoadModel(string path)
        {
            Cursor = Cursors.WaitCursor;
            lblModelPath.Text = "Yükleniyor…";
            lblModelPath.Refresh();
            try
            {
                stt.LoadModel(path);
                lblModelPath.Text = System.IO.Path.GetFileName(path);
                lblModelPath.ForeColor = Color.FromArgb(21, 128, 61);
                tsslStatus.Text = "Konuşma tanıma modeli yüklendi: " + path;
            }
            catch (SpeechServiceException ex)
            {
                // Yeni model yüklenemezse önceki model (varsa) kullanılmaya devam eder
                if (stt.IsModelLoaded)
                {
                    lblModelPath.Text = System.IO.Path.GetFileName(stt.ModelPath) + " (önceki model kullanılıyor)";
                }
                else
                {
                    lblModelPath.Text = "Yüklenemedi";
                    lblModelPath.ForeColor = ListeningColor;
                }
                ShowError(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
                UpdateSttUi();
            }
        }

        private void BtnChooseModel_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Vosk model klasörünü seçin (ör. vosk-model-small-tr-0.3)";
                dialog.UseDescriptionForTitle = true;
                if (stt.ModelPath != null) dialog.SelectedPath = stt.ModelPath;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    LoadModel(dialog.SelectedPath);
            }
        }

        private void BtnRefreshMic_Click(object sender, EventArgs e)
        {
            LoadMicrophones();
        }

        private void BtnListen_Click(object sender, EventArgs e)
        {
            if (!(cmbMic.SelectedItem is MicrophoneInfo mic))
            {
                ShowError("Mikrofon bulunamadı. Bir mikrofon bağlayın ve \"Listeyi Yenile\"ye basın.");
                return;
            }

            try
            {
                stt.StartListening(mic.DeviceNumber);
                lblPartial.Text = "Dinleniyor… konuşmaya başlayın.";
                tsslStatus.Text = "Dinleniyor: " + mic.Name;
            }
            catch (SpeechServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnStopListen_Click(object sender, EventArgs e)
        {
            stt.StopListening();
            tsslStatus.Text = "Dinleme durduruldu.";
        }

        private async void BtnFromFile_Click(object sender, EventArgs e)
        {
            string path;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Konuşma içeren bir WAV dosyası seçin";
                dialog.Filter = "WAV ses dosyası (*.wav)|*.wav";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                path = dialog.FileName;
            }

            recognizingFile = true;
            UpdateSttUi();
            lblPartial.Text = "Dosya tanınıyor: " + System.IO.Path.GetFileName(path);
            try
            {
                IReadOnlyList<TranscriptEntry> results = await stt.RecognizeFileAsync(path);
                lblPartial.Text = results.Count == 0
                    ? "Dosyada tanınabilen bir konuşma bulunamadı."
                    : "Dosya tanındı: " + results.Count + " ifade.";
                tsslStatus.Text = "Dosyadan tanıma tamamlandı: " + System.IO.Path.GetFileName(path);
            }
            catch (SpeechServiceException ex)
            {
                lblPartial.Text = "Dosya tanınamadı.";
                ShowError(ex.Message);
            }
            finally
            {
                recognizingFile = false;
                UpdateSttUi();
            }
        }

        private void BtnClearStt_Click(object sender, EventArgs e)
        {
            rtbStt.Clear();
            transcript.Clear();
            lvTranscript.Items.Clear();
            lblPartial.Text = stt.IsListening ? "Dinleniyor… konuşmaya başlayın." : "";
        }

        /// <summary>Tanınan metni ve zaman damgalı listeyi .txt dosyasına kaydeder.</summary>
        private void BtnSaveStt_Click(object sender, EventArgs e)
        {
            if (rtbStt.TextLength == 0 && transcript.Count == 0)
            {
                MessageBox.Show(this, "Kaydedilecek metin yok. Önce konuşma tanıma yapın.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Tanınan metni kaydet";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "SpeechText_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    TranscriptExporter.Save(dialog.FileName, rtbStt.Text, transcript);
                    tsslStatus.Text = "Metin kaydedildi: " + dialog.FileName;
                    MessageBox.Show(this, "Metin kaydedildi.\n\n" + dialog.FileName, "Kaydedildi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
                {
                    ShowError("Dosya kaydedilemedi: " + ex.Message);
                }
            }
        }

        /// <summary>Tanınan metni sol taraftaki okuma alanına kopyalar (sesten metne → metinden sese).</summary>
        private void BtnCopyToTts_Click(object sender, EventArgs e)
        {
            if (rtbStt.TextLength == 0)
            {
                MessageBox.Show(this, "Aktarılacak tanınmış metin yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            tts?.Stop();
            rtbTts.Text = rtbStt.Text.Trim();
            rtbTts.Focus();
            tsslStatus.Text = "Tanınan metin okuma alanına aktarıldı. \"Oku\" ile dinleyebilirsiniz.";
        }

        private void Stt_PartialResult(object sender, PartialResultEventArgs e)
        {
            RunOnUi(() =>
            {
                if (e.Text.Length > 0)
                    lblPartial.Text = "Ara sonuç: " + e.Text + " …";
                else if (stt.IsListening)
                    lblPartial.Text = "Dinleniyor… konuşmaya başlayın.";
            });
        }

        private void Stt_FinalResult(object sender, TranscriptEventArgs e)
        {
            RunOnUi(() => AppendRecognized(e.Entry));
        }

        private void Stt_LevelChanged(object sender, AudioLevelEventArgs e)
        {
            RunOnUi(() => prgLevel.Value = (int)Math.Clamp(e.Level * 100, 0, 100));
        }

        private void Stt_ListeningChanged(object sender, EventArgs e)
        {
            RunOnUi(() =>
            {
                if (!stt.IsListening)
                {
                    prgLevel.Value = 0;
                    lblPartial.Text = "Dinleme durdu.";
                }
                UpdateSttUi();
            });
        }

        private void Stt_ErrorOccurred(object sender, SpeechErrorEventArgs e)
        {
            RunOnUi(() => ShowError(e.Message));
        }

        /// <summary>Tanınan ifadeyi cümle biçiminde (ilk harf büyük, sonunda nokta) metin alanına ekler.</summary>
        private void AppendRecognized(TranscriptEntry entry)
        {
            string sentence = ToSentence(entry.Text);
            if (sentence.Length == 0) return;

            if (rtbStt.TextLength > 0 && !rtbStt.Text.EndsWith(" ") && !rtbStt.Text.EndsWith("\n"))
                rtbStt.AppendText(" ");
            rtbStt.AppendText(sentence);
            rtbStt.SelectionStart = rtbStt.TextLength;
            rtbStt.ScrollToCaret();

            // Zaman damgalı listeye de ekle
            var formatted = new TranscriptEntry(entry.Time, entry.Source, sentence);
            transcript.Add(formatted);
            var item = new ListViewItem(formatted.Time.ToString("HH:mm:ss"));
            item.SubItems.Add(formatted.Source.ToString());
            item.SubItems.Add(formatted.Text);
            lvTranscript.Items.Add(item);
            item.EnsureVisible();
        }

        /// <summary>Vosk küçük harfli ve noktalamasız sonuç verir; okunabilirlik için cümleye çevrilir.</summary>
        private static string ToSentence(string text)
        {
            text = text?.Trim() ?? "";
            if (text.Length == 0) return text;
            text = char.ToUpper(text[0], Turkish) + text.Substring(1);
            return text.EndsWith(".") || text.EndsWith("?") || text.EndsWith("!") ? text : text + ".";
        }

        private void UpdateSttUi()
        {
            bool listening = stt.IsListening;
            bool busy = listening || recognizingFile;

            SetButtonState(btnListen, !busy && stt.IsModelLoaded && cmbMic.Items.Count > 0, ListeningColor);
            btnStopListen.Enabled = listening;
            btnFromFile.Enabled = !busy && stt.IsModelLoaded;
            btnChooseModel.Enabled = !busy;
            btnRefreshMic.Enabled = !busy;
            cmbMic.Enabled = !busy;
            UpdateActivityIndicator();
        }

        // ---------------------------------------------------------------
        //  Ortak arayüz yardımcıları
        // ---------------------------------------------------------------

        /// <summary>
        /// Başlıktaki göstergede o an hangi işlemin aktif olduğunu gösterir.
        /// Dinleme ve okuma aynı anda sürüyorsa ikisi birlikte yazılır.
        /// </summary>
        private void UpdateActivityIndicator()
        {
            var parts = new List<string>();
            Color color = IdleColor;

            TtsState state = tts?.State ?? TtsState.Idle;
            switch (state)
            {
                case TtsState.Synthesizing:
                    parts.Add("…  OKUMA HAZIRLANIYOR");
                    color = SpeakingColor;
                    break;
                case TtsState.Speaking:
                    parts.Add("▶  SESLİ OKUNUYOR");
                    color = SpeakingColor;
                    break;
                case TtsState.Paused:
                    parts.Add("❚❚  OKUMA DURAKLATILDI");
                    color = PausedColor;
                    break;
            }

            if (recognizingFile)
            {
                parts.Insert(0, "…  DOSYA TANINIYOR");
                color = FileColor;
            }
            else if (stt.IsListening)
            {
                parts.Insert(0, "●  DİNLENİYOR");
                color = ListeningColor;
            }

            // İki işlem birden sürüyorsa göstergeye sığması için kısa adlar kullanılır
            string text = parts.Count == 0 ? "■  HAZIR"
                : parts.Count == 1 ? parts[0]
                : "●  DİNLENİYOR + OKUNUYOR";
            SetActivity(text, color);
        }

        private void SetActivity(string text, Color color)
        {
            lblActivity.Text = text;
            lblActivity.BackColor = color;
        }

        /// <summary>Renkli düğme devre dışıyken gri gösterilir; böylece tıklanabilir olan hemen anlaşılır.</summary>
        private static void SetButtonState(Button button, bool enabled, Color activeColor)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? activeColor : Color.FromArgb(203, 213, 225);
        }

        private static string FormatTime(TimeSpan time) => time.ToString(@"m\:ss");

        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (InvalidOperationException)
            {
                // Form kapanırken gelen olaylar yok sayılır
            }
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            tsslStatus.Text = message.Replace("\n", " "); // Durum çubuğu tek satırdır
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrUi.Stop();
            tts?.Dispose();
            stt.Dispose();
            base.OnFormClosed(e);
        }
    }
}
