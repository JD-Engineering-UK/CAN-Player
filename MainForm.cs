using Peak.Can.Basic;
using System.ComponentModel;

namespace CAN_Player
{
    public partial class MainForm : Form
    {
        private string filePath = string.Empty;
        private Bitrate bitrate = Bitrate.Pcan250;
        private bool repeat = false;
        private int startTime = 0;
        private int endTime = 0;
        private Player player;
        private enum WorkerState
        {
            Idle,
            Loading,
            Playing,
            Stopping
        }
        private WorkerState workerState = WorkerState.Idle;

        public MainForm()
        {
            InitializeComponent();
            player = new Player();
        }

        public void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.bitrate = (int)bitrate;
            Properties.Settings.Default.filepath = filePath;
            Properties.Settings.Default.repeat = repeat;
            Properties.Settings.Default.Save();
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            this.LockControls(true);
            if (Properties.Settings.Default.bitrate > 0)
            {
                bitrate = (Bitrate)Properties.Settings.Default.bitrate;
                switch (bitrate)
                {
                    case Bitrate.Pcan100:
                        baudRate100k.Checked = true;
                        break;
                    case Bitrate.Pcan250:
                        baudRate250k.Checked = true;
                        break;
                    case Bitrate.Pcan500:
                        baudRate500k.Checked = true;
                        break;
                    case Bitrate.Pcan1000:
                        baudRate1M.Checked = true;
                        break;
                }
            }

            if (Properties.Settings.Default.filepath != string.Empty)
            {
                openFileDialog1.FileName = filePath;
            }

            repeat = Properties.Settings.Default.repeat;
            repeatCheckbox.Checked = repeat;
        }
        private void LockControls(bool should_lock)
        {
            PlayBackSettingsGroup.Enabled = !should_lock;
            BaudRateSettingsBox.Enabled = !should_lock;
            FileInfoGroup.Enabled = !should_lock;
            PlayStopBtn.Enabled = !should_lock;
        }

        private void ShowLoading(bool show)
        {
            LoadProgress.Visible = show;
            PlayStopBtn.Visible = !show;
        }

        private void fileSelectBtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }

        private void openFileDialog1_FileOk_1(object sender, CancelEventArgs e)
        {
            filePath = openFileDialog1.FileName;
            fileLabel.Text = filePath;
            fileSelectBtn.Enabled = false;
            workerState = WorkerState.Loading;
            ShowLoading(true);
            LockControls(true);
            backgroundWorker1.RunWorkerAsync();
        }

        private void baudRate100k_CheckedChanged(object sender, EventArgs e)
        {
            if (baudRate100k.Checked)
                bitrate = Bitrate.Pcan100;
        }

        private void baudRate250k_CheckedChanged(object sender, EventArgs e)
        {
            if (baudRate250k.Checked)
                bitrate = Bitrate.Pcan250;
        }

        private void baudRate500k_CheckedChanged(object sender, EventArgs e)
        {
            if (baudRate500k.Checked)
                bitrate = Bitrate.Pcan500;
        }

        private void baudRate1M_CheckedChanged(object sender, EventArgs e)
        {
            if (baudRate1M.Checked)
                bitrate = Bitrate.Pcan1000;
        }

        private void repeatCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            repeat = repeatCheckbox.Checked;
        }

        private void startTimeBox_ValueChanged(object sender, EventArgs e)
        {
            startTime = (int)startTimeBox.Value;
        }

        private void endTimeBox_ValueChanged(object sender, EventArgs e)
        {
            endTime = (int)endTimeBox.Value;
        }

        private void PlayStopBtn_Click(object sender, EventArgs e)
        {
            // TODO: Implement play/stop functionality
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (workerState)
            {
                case WorkerState.Idle:
                    break;
                case WorkerState.Loading:
                    backgroundWorker1.ReportProgress(50);
                    player.LoadFile(filePath);
                    backgroundWorker1.ReportProgress(100);
                    break;
                case WorkerState.Playing:
                    break;
                case WorkerState.Stopping:
                    break;
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            switch (workerState)
            {
                case WorkerState.Idle:
                    break;
                case WorkerState.Loading:
                    LockControls(false);
                    ShowLoading(false);
                    fileSelectBtn.Enabled = true;
                    LoadProgress.Value = 0;
                    break;
                case WorkerState.Playing:
                    break;
                case WorkerState.Stopping:
                    break;
            }
            workerState = WorkerState.Idle;
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (workerState)
            {
                case WorkerState.Idle:
                    break;
                case WorkerState.Loading:
                    LoadProgress.Value = e.ProgressPercentage;
                    if (e.ProgressPercentage == 100)
                    {
                        LockControls(false);
                        ShowLoading(false);
                        fileSelectBtn.Enabled = true;
                        LoadProgress.Value = 0;
                    }
                    break;
                case WorkerState.Playing:
                    break;
                case WorkerState.Stopping:
                    break;
            }
        }
    }
}
