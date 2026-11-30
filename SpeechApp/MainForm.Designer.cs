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
            lnkOpenText = new System.Windows.Forms.LinkLabel();
            lnkSaveWav = new System.Windows.Forms.LinkLabel();
            grpStt = new System.Windows.Forms.GroupBox();
            lblModel = new System.Windows.Forms.Label();
            lblModelPath = new System.Windows.Forms.Label();
            btnChooseModel = new System.Windows.Forms.Button();
            lblMic = new System.Windows.Forms.Label();
            cmbMic = new System.Windows.Forms.ComboBox();
            btnRefreshMic = new System.Windows.Forms.Button();
            btnListen = new System.Windows.Forms.Button();
            btnStopListen = new System.Windows.Forms.Button();
            btnFromFile = new System.Windows.Forms.Button();
            lblLevel = new System.Windows.Forms.Label();
            prgLevel = new System.Windows.Forms.ProgressBar();
            lblPartial = new System.Windows.Forms.Label();
            lblSttText = new System.Windows.Forms.Label();
            rtbStt = new System.Windows.Forms.RichTextBox();
            btnClearStt = new System.Windows.Forms.Button();
            lblHistory = new System.Windows.Forms.Label();
            lvTranscript = new System.Windows.Forms.ListView();
            colTime = new System.Windows.Forms.ColumnHeader();
            colSource = new System.Windows.Forms.ColumnHeader();
            colText = new System.Windows.Forms.ColumnHeader();
            btnSaveStt = new System.Windows.Forms.Button();
            btnCopyToTts = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            tmrUi = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            grpTts.SuspendLayout();
            grpStt.SuspendLayout();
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
            grpTts.Controls.Add(lnkSaveWav);
            grpTts.Controls.Add(lnkOpenText);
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
            lblTtsCharCount.Location = new System.Drawing.Point(330, 330);
            lblTtsCharCount.Name = "lblTtsCharCount";
            lblTtsCharCount.Size = new System.Drawing.Size(188, 18);
            lblTtsCharCount.TabIndex = 15;
            lblTtsCharCount.Text = "0 kelime · 0 / 5000";
            lblTtsCharCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lnkOpenText
            //
            lnkOpenText.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lnkOpenText.AutoSize = true;
            lnkOpenText.Font = new System.Drawing.Font("Segoe UI", 9F);
            lnkOpenText.Location = new System.Drawing.Point(12, 331);
            lnkOpenText.Name = "lnkOpenText";
            lnkOpenText.Size = new System.Drawing.Size(150, 15);
            lnkOpenText.TabIndex = 16;
            lnkOpenText.TabStop = true;
            lnkOpenText.Text = "Metin dosyası aç (.txt)…";
            lnkOpenText.LinkClicked += LnkOpenText_LinkClicked;
            //
            // lnkSaveWav
            //
            lnkSaveWav.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lnkSaveWav.AutoSize = true;
            lnkSaveWav.Font = new System.Drawing.Font("Segoe UI", 9F);
            lnkSaveWav.Location = new System.Drawing.Point(176, 331);
            lnkSaveWav.Name = "lnkSaveWav";
            lnkSaveWav.Size = new System.Drawing.Size(150, 15);
            lnkSaveWav.TabIndex = 17;
            lnkSaveWav.TabStop = true;
            lnkSaveWav.Text = "Sesi .wav olarak kaydet…";
            lnkSaveWav.LinkClicked += LnkSaveWav_LinkClicked;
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
            lblTtsProgress.Text = "Okunacak metni yazın ve \"Oku\" düğmesine (veya Ctrl+Enter) basın.";
            //
            // grpStt
            //
            grpStt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grpStt.Controls.Add(btnCopyToTts);
            grpStt.Controls.Add(btnSaveStt);
            grpStt.Controls.Add(lvTranscript);
            grpStt.Controls.Add(lblHistory);
            grpStt.Controls.Add(btnClearStt);
            grpStt.Controls.Add(rtbStt);
            grpStt.Controls.Add(lblSttText);
            grpStt.Controls.Add(lblPartial);
            grpStt.Controls.Add(prgLevel);
            grpStt.Controls.Add(lblLevel);
            grpStt.Controls.Add(btnFromFile);
            grpStt.Controls.Add(btnStopListen);
            grpStt.Controls.Add(btnListen);
            grpStt.Controls.Add(btnRefreshMic);
            grpStt.Controls.Add(cmbMic);
            grpStt.Controls.Add(lblMic);
            grpStt.Controls.Add(btnChooseModel);
            grpStt.Controls.Add(lblModelPath);
            grpStt.Controls.Add(lblModel);
            grpStt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            grpStt.Location = new System.Drawing.Point(552, 76);
            grpStt.Name = "grpStt";
            grpStt.Size = new System.Drawing.Size(536, 590);
            grpStt.TabIndex = 2;
            grpStt.TabStop = false;
            grpStt.Text = "Sesten Metne (Speech-to-Text)";
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblModel.Location = new System.Drawing.Point(12, 32);
            lblModel.Name = "lblModel";
            lblModel.Size = new System.Drawing.Size(44, 15);
            lblModel.TabIndex = 0;
            lblModel.Text = "Model:";
            //
            // lblModelPath
            //
            lblModelPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblModelPath.AutoEllipsis = true;
            lblModelPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblModelPath.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblModelPath.Location = new System.Drawing.Point(80, 32);
            lblModelPath.Name = "lblModelPath";
            lblModelPath.Size = new System.Drawing.Size(326, 18);
            lblModelPath.TabIndex = 1;
            lblModelPath.Text = "Yüklenmedi";
            //
            // btnChooseModel
            //
            btnChooseModel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnChooseModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnChooseModel.Location = new System.Drawing.Point(412, 26);
            btnChooseModel.Name = "btnChooseModel";
            btnChooseModel.Size = new System.Drawing.Size(112, 28);
            btnChooseModel.TabIndex = 2;
            btnChooseModel.Text = "Model Seç…";
            btnChooseModel.UseVisualStyleBackColor = true;
            btnChooseModel.Click += BtnChooseModel_Click;
            //
            // lblMic
            //
            lblMic.AutoSize = true;
            lblMic.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblMic.Location = new System.Drawing.Point(12, 68);
            lblMic.Name = "lblMic";
            lblMic.Size = new System.Drawing.Size(59, 15);
            lblMic.TabIndex = 3;
            lblMic.Text = "Mikrofon:";
            //
            // cmbMic
            //
            cmbMic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbMic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMic.Font = new System.Drawing.Font("Segoe UI", 9F);
            cmbMic.Location = new System.Drawing.Point(80, 64);
            cmbMic.Name = "cmbMic";
            cmbMic.Size = new System.Drawing.Size(326, 23);
            cmbMic.TabIndex = 4;
            //
            // btnRefreshMic
            //
            btnRefreshMic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefreshMic.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnRefreshMic.Location = new System.Drawing.Point(412, 62);
            btnRefreshMic.Name = "btnRefreshMic";
            btnRefreshMic.Size = new System.Drawing.Size(112, 28);
            btnRefreshMic.TabIndex = 5;
            btnRefreshMic.Text = "Listeyi Yenile";
            btnRefreshMic.UseVisualStyleBackColor = true;
            btnRefreshMic.Click += BtnRefreshMic_Click;
            //
            // btnListen
            //
            btnListen.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnListen.FlatAppearance.BorderSize = 0;
            btnListen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnListen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btnListen.ForeColor = System.Drawing.Color.White;
            btnListen.Location = new System.Drawing.Point(12, 102);
            btnListen.Name = "btnListen";
            btnListen.Size = new System.Drawing.Size(176, 36);
            btnListen.TabIndex = 6;
            btnListen.Text = "●  Dinlemeye Başla";
            btnListen.UseVisualStyleBackColor = false;
            btnListen.Click += BtnListen_Click;
            //
            // btnStopListen
            //
            btnStopListen.Enabled = false;
            btnStopListen.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnStopListen.Location = new System.Drawing.Point(194, 102);
            btnStopListen.Name = "btnStopListen";
            btnStopListen.Size = new System.Drawing.Size(120, 36);
            btnStopListen.TabIndex = 7;
            btnStopListen.Text = "■  Durdur";
            btnStopListen.UseVisualStyleBackColor = true;
            btnStopListen.Click += BtnStopListen_Click;
            //
            // btnFromFile
            //
            btnFromFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnFromFile.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnFromFile.Location = new System.Drawing.Point(320, 102);
            btnFromFile.Name = "btnFromFile";
            btnFromFile.Size = new System.Drawing.Size(204, 36);
            btnFromFile.TabIndex = 8;
            btnFromFile.Text = "Dosyadan Tanı (.wav)…";
            btnFromFile.UseVisualStyleBackColor = true;
            btnFromFile.Click += BtnFromFile_Click;
            //
            // lblLevel
            //
            lblLevel.AutoSize = true;
            lblLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblLevel.Location = new System.Drawing.Point(12, 150);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new System.Drawing.Size(66, 15);
            lblLevel.TabIndex = 9;
            lblLevel.Text = "Ses düzeyi:";
            //
            // prgLevel
            //
            prgLevel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            prgLevel.Location = new System.Drawing.Point(90, 151);
            prgLevel.Name = "prgLevel";
            prgLevel.Size = new System.Drawing.Size(434, 14);
            prgLevel.TabIndex = 10;
            //
            // lblPartial
            //
            lblPartial.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblPartial.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic);
            lblPartial.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblPartial.Location = new System.Drawing.Point(12, 174);
            lblPartial.Name = "lblPartial";
            lblPartial.Size = new System.Drawing.Size(512, 40);
            lblPartial.TabIndex = 11;
            lblPartial.Text = "Dinlemeye başladığınızda, konuşurken anlık sonuç burada görünür.";
            //
            // lblSttText
            //
            lblSttText.AutoSize = true;
            lblSttText.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSttText.Location = new System.Drawing.Point(12, 218);
            lblSttText.Name = "lblSttText";
            lblSttText.Size = new System.Drawing.Size(86, 15);
            lblSttText.TabIndex = 12;
            lblSttText.Text = "Tanınan metin:";
            //
            // rtbStt
            //
            rtbStt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbStt.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            rtbStt.Location = new System.Drawing.Point(12, 238);
            rtbStt.Name = "rtbStt";
            rtbStt.Size = new System.Drawing.Size(512, 136);
            rtbStt.TabIndex = 13;
            rtbStt.Text = "";
            //
            // btnClearStt
            //
            btnClearStt.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnClearStt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnClearStt.Location = new System.Drawing.Point(396, 534);
            btnClearStt.Name = "btnClearStt";
            btnClearStt.Size = new System.Drawing.Size(128, 36);
            btnClearStt.TabIndex = 14;
            btnClearStt.Text = "Temizle";
            btnClearStt.UseVisualStyleBackColor = true;
            btnClearStt.Click += BtnClearStt_Click;
            //
            // lblHistory
            //
            lblHistory.AutoSize = true;
            lblHistory.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblHistory.Location = new System.Drawing.Point(12, 382);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new System.Drawing.Size(140, 15);
            lblHistory.TabIndex = 15;
            lblHistory.Text = "Zaman damgalı sonuçlar:";
            //
            // lvTranscript
            //
            lvTranscript.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lvTranscript.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { colTime, colSource, colText });
            lvTranscript.Font = new System.Drawing.Font("Segoe UI", 9F);
            lvTranscript.FullRowSelect = true;
            lvTranscript.GridLines = true;
            lvTranscript.Location = new System.Drawing.Point(12, 402);
            lvTranscript.Name = "lvTranscript";
            lvTranscript.Size = new System.Drawing.Size(512, 120);
            lvTranscript.TabIndex = 16;
            lvTranscript.UseCompatibleStateImageBehavior = false;
            lvTranscript.View = System.Windows.Forms.View.Details;
            //
            // colTime
            //
            colTime.Text = "Saat";
            colTime.Width = 70;
            //
            // colSource
            //
            colSource.Text = "Kaynak";
            colSource.Width = 75;
            //
            // colText
            //
            colText.Text = "Tanınan ifade";
            colText.Width = 340;
            //
            // btnSaveStt
            //
            btnSaveStt.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnSaveStt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnSaveStt.Location = new System.Drawing.Point(12, 534);
            btnSaveStt.Name = "btnSaveStt";
            btnSaveStt.Size = new System.Drawing.Size(180, 36);
            btnSaveStt.TabIndex = 17;
            btnSaveStt.Text = "Metni Kaydet (.txt)…";
            btnSaveStt.UseVisualStyleBackColor = true;
            btnSaveStt.Click += BtnSaveStt_Click;
            //
            // btnCopyToTts
            //
            btnCopyToTts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnCopyToTts.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            btnCopyToTts.Location = new System.Drawing.Point(198, 534);
            btnCopyToTts.Name = "btnCopyToTts";
            btnCopyToTts.Size = new System.Drawing.Size(190, 36);
            btnCopyToTts.TabIndex = 18;
            btnCopyToTts.Text = "◀  Okuma Alanına Aktar";
            btnCopyToTts.UseVisualStyleBackColor = true;
            btnCopyToTts.Click += BtnCopyToTts_Click;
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
            Controls.Add(grpStt);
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
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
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
        private System.Windows.Forms.LinkLabel lnkOpenText;
        private System.Windows.Forms.LinkLabel lnkSaveWav;
        private System.Windows.Forms.GroupBox grpStt;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblModelPath;
        private System.Windows.Forms.Button btnChooseModel;
        private System.Windows.Forms.Label lblMic;
        private System.Windows.Forms.ComboBox cmbMic;
        private System.Windows.Forms.Button btnRefreshMic;
        private System.Windows.Forms.Button btnListen;
        private System.Windows.Forms.Button btnStopListen;
        private System.Windows.Forms.Button btnFromFile;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ProgressBar prgLevel;
        private System.Windows.Forms.Label lblPartial;
        private System.Windows.Forms.Label lblSttText;
        private System.Windows.Forms.RichTextBox rtbStt;
        private System.Windows.Forms.Button btnClearStt;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.ListView lvTranscript;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colSource;
        private System.Windows.Forms.ColumnHeader colText;
        private System.Windows.Forms.Button btnSaveStt;
        private System.Windows.Forms.Button btnCopyToTts;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.Timer tmrUi;
    }
}
