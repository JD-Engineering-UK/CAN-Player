namespace CAN_Player
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            fileLabel = new Label();
            fileSelectBtn = new Button();
            openFileDialog1 = new OpenFileDialog();
            baudRate100k = new RadioButton();
            baudRate250k = new RadioButton();
            baudRate500k = new RadioButton();
            baudRate1M = new RadioButton();
            BaudRateSettingsBox = new GroupBox();
            PlayBackSettingsGroup = new GroupBox();
            endTimeBox = new NumericUpDown();
            startTimeBox = new NumericUpDown();
            repeatCheckbox = new CheckBox();
            label2 = new Label();
            label1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            FileInfoGroup = new GroupBox();
            PlayStopBtn = new Button();
            LoadProgress = new ProgressBar();
            BaudRateSettingsBox.SuspendLayout();
            PlayBackSettingsGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)endTimeBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)startTimeBox).BeginInit();
            SuspendLayout();
            // 
            // fileLabel
            // 
            fileLabel.AutoSize = true;
            fileLabel.Location = new Point(93, 16);
            fileLabel.Name = "fileLabel";
            fileLabel.Size = new Size(91, 15);
            fileLabel.TabIndex = 0;
            fileLabel.Text = "No File Selected";
            // 
            // fileSelectBtn
            // 
            fileSelectBtn.AllowDrop = true;
            fileSelectBtn.Location = new Point(12, 12);
            fileSelectBtn.Name = "fileSelectBtn";
            fileSelectBtn.Size = new Size(75, 23);
            fileSelectBtn.TabIndex = 1;
            fileSelectBtn.Text = "Select File";
            fileSelectBtn.UseVisualStyleBackColor = true;
            fileSelectBtn.Click += fileSelectBtn_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk_1;
            // 
            // baudRate100k
            // 
            baudRate100k.AutoSize = true;
            baudRate100k.Location = new Point(6, 25);
            baudRate100k.Name = "baudRate100k";
            baudRate100k.Size = new Size(71, 19);
            baudRate100k.TabIndex = 4;
            baudRate100k.Text = "100 kbps";
            baudRate100k.UseVisualStyleBackColor = true;
            baudRate100k.CheckedChanged += baudRate100k_CheckedChanged;
            // 
            // baudRate250k
            // 
            baudRate250k.AutoSize = true;
            baudRate250k.Checked = true;
            baudRate250k.Location = new Point(6, 50);
            baudRate250k.Name = "baudRate250k";
            baudRate250k.Size = new Size(71, 19);
            baudRate250k.TabIndex = 5;
            baudRate250k.TabStop = true;
            baudRate250k.Text = "250 kbps";
            baudRate250k.UseVisualStyleBackColor = true;
            baudRate250k.CheckedChanged += baudRate250k_CheckedChanged;
            // 
            // baudRate500k
            // 
            baudRate500k.AutoSize = true;
            baudRate500k.Location = new Point(6, 75);
            baudRate500k.Name = "baudRate500k";
            baudRate500k.Size = new Size(71, 19);
            baudRate500k.TabIndex = 6;
            baudRate500k.Text = "500 kbps";
            baudRate500k.UseVisualStyleBackColor = true;
            baudRate500k.CheckedChanged += baudRate500k_CheckedChanged;
            // 
            // baudRate1M
            // 
            baudRate1M.AutoSize = true;
            baudRate1M.Location = new Point(6, 100);
            baudRate1M.Name = "baudRate1M";
            baudRate1M.Size = new Size(64, 19);
            baudRate1M.TabIndex = 7;
            baudRate1M.Text = "1 Mbps";
            baudRate1M.UseVisualStyleBackColor = true;
            baudRate1M.CheckedChanged += baudRate1M_CheckedChanged;
            // 
            // BaudRateSettingsBox
            // 
            BaudRateSettingsBox.Controls.Add(baudRate500k);
            BaudRateSettingsBox.Controls.Add(baudRate100k);
            BaudRateSettingsBox.Controls.Add(baudRate1M);
            BaudRateSettingsBox.Controls.Add(baudRate250k);
            BaudRateSettingsBox.Location = new Point(12, 41);
            BaudRateSettingsBox.Name = "BaudRateSettingsBox";
            BaudRateSettingsBox.Size = new Size(230, 135);
            BaudRateSettingsBox.TabIndex = 9;
            BaudRateSettingsBox.TabStop = false;
            BaudRateSettingsBox.Text = "Baud Rate";
            // 
            // PlayBackSettingsGroup
            // 
            PlayBackSettingsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            PlayBackSettingsGroup.Controls.Add(endTimeBox);
            PlayBackSettingsGroup.Controls.Add(startTimeBox);
            PlayBackSettingsGroup.Controls.Add(repeatCheckbox);
            PlayBackSettingsGroup.Controls.Add(label2);
            PlayBackSettingsGroup.Controls.Add(label1);
            PlayBackSettingsGroup.Location = new Point(12, 182);
            PlayBackSettingsGroup.Name = "PlayBackSettingsGroup";
            PlayBackSettingsGroup.Size = new Size(230, 256);
            PlayBackSettingsGroup.TabIndex = 10;
            PlayBackSettingsGroup.TabStop = false;
            PlayBackSettingsGroup.Text = "Playback Settings";
            // 
            // endTimeBox
            // 
            endTimeBox.Location = new Point(104, 46);
            endTimeBox.Name = "endTimeBox";
            endTimeBox.Size = new Size(120, 23);
            endTimeBox.TabIndex = 4;
            endTimeBox.ValueChanged += endTimeBox_ValueChanged;
            // 
            // startTimeBox
            // 
            startTimeBox.Location = new Point(104, 17);
            startTimeBox.Name = "startTimeBox";
            startTimeBox.Size = new Size(120, 23);
            startTimeBox.TabIndex = 3;
            startTimeBox.ValueChanged += startTimeBox_ValueChanged;
            // 
            // repeatCheckbox
            // 
            repeatCheckbox.AutoSize = true;
            repeatCheckbox.Location = new Point(6, 81);
            repeatCheckbox.Name = "repeatCheckbox";
            repeatCheckbox.Size = new Size(112, 19);
            repeatCheckbox.TabIndex = 2;
            repeatCheckbox.Text = "Repeat Playback";
            repeatCheckbox.UseVisualStyleBackColor = true;
            repeatCheckbox.CheckedChanged += repeatCheckbox_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 48);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "End Time (s)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 0;
            label1.Text = "Start Time (s)";
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.WorkerSupportsCancellation = true;
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
            backgroundWorker1.RunWorkerCompleted += backgroundWorker1_RunWorkerCompleted;
            // 
            // FileInfoGroup
            // 
            FileInfoGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FileInfoGroup.Location = new Point(248, 12);
            FileInfoGroup.Name = "FileInfoGroup";
            FileInfoGroup.Size = new Size(540, 348);
            FileInfoGroup.TabIndex = 11;
            FileInfoGroup.TabStop = false;
            FileInfoGroup.Text = "File Info";
            // 
            // PlayStopBtn
            // 
            PlayStopBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PlayStopBtn.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PlayStopBtn.Location = new Point(248, 366);
            PlayStopBtn.Name = "PlayStopBtn";
            PlayStopBtn.Size = new Size(540, 72);
            PlayStopBtn.TabIndex = 12;
            PlayStopBtn.Text = "Play";
            PlayStopBtn.UseVisualStyleBackColor = true;
            PlayStopBtn.Click += PlayStopBtn_Click;
            // 
            // LoadProgress
            // 
            LoadProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            LoadProgress.Location = new Point(248, 366);
            LoadProgress.Name = "LoadProgress";
            LoadProgress.Size = new Size(540, 72);
            LoadProgress.TabIndex = 0;
            LoadProgress.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LoadProgress);
            Controls.Add(PlayStopBtn);
            Controls.Add(FileInfoGroup);
            Controls.Add(PlayBackSettingsGroup);
            Controls.Add(BaudRateSettingsBox);
            Controls.Add(fileSelectBtn);
            Controls.Add(fileLabel);
            MinimumSize = new Size(500, 489);
            Name = "MainForm";
            Text = "CAN Player";
            FormClosing += OnFormClosing;
            Load += MainForm_Load;
            BaudRateSettingsBox.ResumeLayout(false);
            BaudRateSettingsBox.PerformLayout();
            PlayBackSettingsGroup.ResumeLayout(false);
            PlayBackSettingsGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)endTimeBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)startTimeBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label fileLabel;
        private Button fileSelectBtn;
        private OpenFileDialog openFileDialog1;
        private RadioButton baudRate100k;
        private RadioButton baudRate250k;
        private RadioButton baudRate500k;
        private RadioButton baudRate1M;
        private GroupBox BaudRateSettingsBox;
        private GroupBox PlayBackSettingsGroup;
        private NumericUpDown endTimeBox;
        private NumericUpDown startTimeBox;
        private CheckBox repeatCheckbox;
        private Label label2;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox FileInfoGroup;
        private Button PlayStopBtn;
        private ProgressBar LoadProgress;
    }
}
