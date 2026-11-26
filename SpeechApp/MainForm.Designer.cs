namespace SpeechApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new System.Windows.Forms.Panel();
            lblActivity = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            grpTts = new System.Windows.Forms.GroupBox();
            rtbTts = new System.Windows.Forms.RichTextBox();
            lblVoice = new System.Windows.Forms.Label();
            cmbVoice = new System.Windows.Forms.ComboBox();
            lblRate = new System.Windows.Forms.Label();
            trkRate = new System.Windows.Forms.TrackBar();
            lblRateValue = new System.Windows.Forms.Label();
            lblVolume = new System.Windows.Forms.Label();
            trkVolume = new System.Windows.Forms.TrackBar();
            lblVolumeValue = new System.Windows.Forms.Label();
            btnSpeak = new System.Windows.Forms.Button();
            btnPause = new System.Windows.Forms.Button();
            btnStopTts = new System.Windows.Forms.Button();
            btnClearTts = new System.Windows.Forms.Button();
            prgTts = new System.Windows.Forms.ProgressBar();
            lblTtsProgress = new System.Windows.Forms.Label();
            lblTtsCharCount = new System.Windows.Forms.Label();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            tmrUi = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblActivity);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1100, 66);
            pnlHeader.TabIndex = 0;
            //
            // lblActivity
            //
            lblActivity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblActivity.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblActivity.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            lblActivity.ForeColor = System.Drawing.Color.White;
            lblActivity.Location = new System.Drawing.Point(778, 13);
            lblActivity.Name = "lblActivity";
            lblActivity.Size = new System.Drawing.Size(310, 40);
            lblActivity.TabIndex = 2;
            lblActivity.Text = "■  HAZIR";
            lblActivity.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new System.Drawing.Point(14, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(400, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Metni sesli okur (Text-to-Speech) ve mikrofondan alınan konuşmayı metne çevirir (Speech-to-Text).";
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(250, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Konuşma ⇄ Metin Dönüştürücü";
            //
            // grpTts
            //
            grpTts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            grpTts.Controls.Add(lblTtsCharCount);
            grpTts.Controls.Add(lblTtsProgress);
            grpTts.Controls.Add(prgTts);
            grpTts.Controls.Add(btnClearTts);
            grpTts.Controls.Add(btnStopTts);
            grpTts.Controls.Add(btnPause);
            grpTts.Controls.Add(btnSpeak);
            grpTts.Controls.Add(lblVolumeValue);
            grpTts.Controls.Add(trkVolume);
            grpTts.Controls.Add(lblVolume);
            grpTts.Controls.Add(lblRateValue);
            grpTts.Controls.Add(trkRate);
            grpTts.Controls.Add(lblRate);
            grpTts.Controls.Add(cmbVoice);
            grpTts.Controls.Add(lblVoice);
            grpTts.Controls.Add(rtbTts);
            grpTts.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            grpTts.Location = new System.Drawing.Point(12, 76);
            grpTts.Name = "grpTts";
            grpTts.Size = new System.Drawing.Size(530, 590);
            grpTts.TabIndex = 1;
            grpTts.TabStop = false;
            grpTts.Text = "Metinden Sese (Text-to-Speech)";
            //
            // rtbTts
            //
            rtbTts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbTts.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            rtbTts.Location = new System.Drawing.Point(12, 26);
            rtbTts.Name = "rtbTts";
            rtbTts.Size = new System.Drawing.Size(506, 300);
            rtbTts.TabIndex = 0;
            rtbTts.Text = "";
            rtbTts.TextChanged += RtbTts_TextChanged;
            //
            // lblTtsCharCount
            //
            lblTtsCharCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblTtsCharCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblTtsCharCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblTtsCharCount.Location = new System.Drawing.Point(358, 330);
            lblTtsCharCount.Name = "lblTtsCharCount";
            lblTtsCharCount.Size = new System.Drawing.Size(160, 18);
            lblTtsCharCount.TabIndex = 15;
            lblTtsCharCount.Text = "0 / 5000";
            lblTtsCharCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblVoice
            //
            lblVoice.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblVoice.AutoSize = true;
            lblVoice.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblVoice.Location = new System.Drawing.Point(12, 362);
            lblVoice.Name = "lblVoice";
            lblVoice.Size = new System.Drawing.Size(29, 15);
            lblVoice.TabIndex = 1;
            lblVoice.Text = "Ses:";
            //
            // cmbVoice
            //
            cmbVoice.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbVoice.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmbVoice.Location = new System.Drawing.Point(96, 358);
            cmbVoice.Name = "cmbVoice";
            cmbVoice.Size = new System.Drawing.Size(422, 23);
            cmbVoice.TabIndex = 2;
            //
            // lblRate
            //
            lblRate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblRate.AutoSize = true;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblRate.Location = new System.Drawing.Point(12, 400);
            lblRate.Name = "lblRate";
            lblRate.Size = new System.Drawing.Size(65, 15);
            lblRate.TabIndex = 3;
            lblRate.Text = "Okuma hızı:";
            //
            // trkRate
            //
            trkRate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            trkRate.AutoSize = false;
            trkRate.LargeChange = 2;
            trkRate.Location = new System.Drawing.Point(90, 394);
            trkRate.Maximum = 10;
            trkRate.Minimum = -5;
            trkRate.Name = "trkRate";
            trkRate.Size = new System.Drawing.Size(360, 30);
            trkRate.TabIndex = 4;
            trkRate.TickFrequency = 1;
            trkRate.ValueChanged += TrkRate_ValueChanged;
            //
            // lblRateValue
            //
            lblRateValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblRateValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblRateValue.Location = new System.Drawing.Point(456, 398);
            lblRateValue.Name = "lblRateValue";
            lblRateValue.Size = new System.Drawing.Size(62, 18);
            lblRateValue.TabIndex = 5;
            lblRateValue.Text = "1,0x";
            lblRateValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblVolume
            //
            lblVolume.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblVolume.AutoSize = true;
            lblVolume.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblVolume.Location = new System.Drawing.Point(12, 438);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new System.Drawing.Size(66, 15);
            lblVolume.TabIndex = 6;
            lblVolume.Text = "Ses düzeyi:";
            //
            // trkVolume
            //
            trkVolume.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            trkVolume.AutoSize = false;
            trkVolume.LargeChange = 10;
            trkVolume.Location = new System.Drawing.Point(90, 432);
            trkVolume.Maximum = 100;
            trkVolume.Name = "trkVolume";
            trkVolume.Size = new System.Drawing.Size(360, 30);
            trkVolume.TabIndex = 7;
            trkVolume.TickFrequency = 10;
            trkVolume.Value = 100;
            trkVolume.ValueChanged += TrkVolume_ValueChanged;
            //
            // lblVolumeValue
            //
            lblVolumeValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblVolumeValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblVolumeValue.Location = new System.Drawing.Point(456, 436);
            lblVolumeValue.Name = "lblVolumeValue";
            lblVolumeValue.Size = new System.Drawing.Size(62, 18);
            lblVolumeValue.TabIndex = 8;
            lblVolumeValue.Text = "%100";
            lblVolumeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnSpeak
            //
            btnSpeak.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSpeak.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSpeak.FlatAppearance.BorderSize = 0;
            btnSpeak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSpeak.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnSpeak.ForeColor = System.Drawing.Color.White;
            btnSpeak.Location = new System.Drawing.Point(12, 476);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new System.Drawing.Size(120, 36);
            btnSpeak.TabIndex = 9;
            btnSpeak.Text = "▶  Oku";
            btnSpeak.UseVisualStyleBackColor = false;
            btnSpeak.Click += BtnSpeak_Click;
            //
            // btnPause
            //
            btnPause.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnPause.Enabled = false;
            btnPause.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnPause.Location = new System.Drawing.Point(138, 476);
            btnPause.Name = "btnPause";
            btnPause.Size = new System.Drawing.Size(120, 36);
            btnPause.TabIndex = 10;
            btnPause.Text = "❚❚  Duraklat";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += BtnPause_Click;
            //
            // btnStopTts
            //
            btnStopTts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnStopTts.Enabled = false;
            btnStopTts.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnStopTts.Location = new System.Drawing.Point(264, 476);
            btnStopTts.Name = "btnStopTts";
            btnStopTts.Size = new System.Drawing.Size(120, 36);
            btnStopTts.TabIndex = 11;
            btnStopTts.Text = "■  Durdur";
            btnStopTts.UseVisualStyleBackColor = true;
            btnStopTts.Click += BtnStopTts_Click;
            //
            // btnClearTts
            //
            btnClearTts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnClearTts.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnClearTts.Location = new System.Drawing.Point(390, 476);
            btnClearTts.Name = "btnClearTts";
            btnClearTts.Size = new System.Drawing.Size(128, 36);
            btnClearTts.TabIndex = 12;
            btnClearTts.Text = "Temizle";
            btnClearTts.UseVisualStyleBackColor = true;
            btnClearTts.Click += BtnClearTts_Click;
            //
            // prgTts
            //
            prgTts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            prgTts.Location = new System.Drawing.Point(12, 528);
            prgTts.Maximum = 1000;
            prgTts.Name = "prgTts";
            prgTts.Size = new System.Drawing.Size(506, 14);
            prgTts.TabIndex = 13;
            //
            // lblTtsProgress
            //
            lblTtsProgress.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTtsProgress.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblTtsProgress.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblTtsProgress.Location = new System.Drawing.Point(12, 548);
            lblTtsProgress.Name = "lblTtsProgress";
            lblTtsProgress.Size = new System.Drawing.Size(506, 30);
            lblTtsProgress.TabIndex = 14;
            lblTtsProgress.Text = "Okunacak metni yazın ve \"Oku\" düğmesine basın.";
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslStatus });
            statusStrip.Location = new System.Drawing.Point(0, 678);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1100, 22);
            statusStrip.TabIndex = 3;
            //
            // tsslStatus
            //
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new System.Drawing.Size(40, 17);
            tsslStatus.Text = "Hazır";
            //
            // tmrUi
            //
            tmrUi.Interval = 80;
            tmrUi.Tick += TmrUi_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1100, 700);
            Controls.Add(grpTts);
            Controls.Add(statusStrip);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(1000, 640);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Konuşma ve Metin Dönüştürücü";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.GroupBox grpTts;
        private System.Windows.Forms.RichTextBox rtbTts;
        private System.Windows.Forms.Label lblVoice;
        private System.Windows.Forms.ComboBox cmbVoice;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TrackBar trkRate;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStopTts;
        private System.Windows.Forms.Button btnClearTts;
        private System.Windows.Forms.ProgressBar prgTts;
        private System.Windows.Forms.Label lblTtsProgress;
        private System.Windows.Forms.Label lblTtsCharCount;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.Timer tmrUi;
    }
}
