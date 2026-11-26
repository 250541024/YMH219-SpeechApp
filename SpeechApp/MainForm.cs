using System;
using System.Collections.Generic;
using System.Drawing;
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

        private readonly ITextToSpeechService tts;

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

            lblTtsCharCount.Text = "0 / " + WindowsTextToSpeechService.MaxTextLength;
            rtbTts.MaxLength = WindowsTextToSpeechService.MaxTextLength;
            UpdateTtsUi();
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
            lblTtsCharCount.Text = rtbTts.TextLength + " / " + WindowsTextToSpeechService.MaxTextLength;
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
        //  Ortak arayüz yardımcıları
        // ---------------------------------------------------------------

        /// <summary>Başlıktaki göstergede o an hangi işlemin aktif olduğunu gösterir.</summary>
        private void UpdateActivityIndicator()
        {
            TtsState state = tts?.State ?? TtsState.Idle;
            switch (state)
            {
                case TtsState.Synthesizing:
                    SetActivity("…  OKUMA HAZIRLANIYOR", SpeakingColor);
                    break;
                case TtsState.Speaking:
                    SetActivity("▶  SESLİ OKUNUYOR", SpeakingColor);
                    break;
                case TtsState.Paused:
                    SetActivity("❚❚  OKUMA DURAKLATILDI", PausedColor);
                    break;
                default:
                    SetActivity("■  HAZIR", IdleColor);
                    break;
            }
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
            tsslStatus.Text = message;
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrUi.Stop();
            tts?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
