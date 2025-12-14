using System;
using System.Drawing;
using System.Windows.Forms;

namespace snake1
{
    // DoubleBufferedPanel for smooth painting
    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }
    }

    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Top title + main controls + status panel on right
            this.lblTitle = new Label();
            this.pnlMain = new DoubleBufferedPanel();
            this.btnStart = new Button();
            this.btnPause = new Button();
            this.btnSettings = new Button();
            this.tmrMain = new System.Windows.Forms.Timer(this.components);

            // Right-side status panel
            this.pnlStatus = new Panel();
            this.lblScore = new Label();
            this.lblHighScore = new Label();
            this.lblLevel = new Label();
            this.pbLevelProgress = new ProgressBar();
            this.lblFoodType = new Label();
            this.btnSoundToggle = new Button();
            this.lblInstructions = new Label();

            // Form
            this.SuspendLayout();

            // TITLE
            this.lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Text = "SNAKE GAME — Advanced";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTitle.Location = new Point(18, 10);
            this.lblTitle.Size = new Size(520, 46);

            // MAIN PANEL (Game surface)
            // Keep panel square and multiples of tileSize (20 * 26 = 520 used here)
            this.pnlMain.BackColor = Color.FromArgb(18, 18, 18);
            this.pnlMain.BorderStyle = BorderStyle.FixedSingle;
            this.pnlMain.Location = new Point(18, 70);
            this.pnlMain.Size = new Size(520, 520);
            this.pnlMain.Paint += new PaintEventHandler(this.pnlMain_Paint);
            this.pnlMain.TabIndex = 0;

            // START BUTTON
            this.btnStart.Text = "Start";
            this.btnStart.FlatStyle = FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.BackColor = Color.FromArgb(45, 150, 70);
            this.btnStart.ForeColor = Color.White;
            this.btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnStart.Location = new Point(18, 605);
            this.btnStart.Size = new Size(110, 40);
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            // PAUSE BUTTON
            this.btnPause.Text = "Pause";
            this.btnPause.FlatStyle = FlatStyle.Flat;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.BackColor = Color.FromArgb(200, 160, 0);
            this.btnPause.ForeColor = Color.White;
            this.btnPause.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnPause.Location = new Point(140, 605);
            this.btnPause.Size = new Size(110, 40);
            this.btnPause.Click += new EventHandler(this.btnPause_Click);

            // SETTINGS BUTTON
            this.btnSettings.Text = "Settings";
            this.btnSettings.FlatStyle = FlatStyle.Flat;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.BackColor = Color.FromArgb(70, 130, 180);
            this.btnSettings.ForeColor = Color.White;
            this.btnSettings.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSettings.Location = new Point(262, 605);
            this.btnSettings.Size = new Size(110, 40);
            this.btnSettings.Click += new EventHandler(this.btnSettings_Click);

            // TIMER
            this.tmrMain.Interval = 150;
            this.tmrMain.Tick += new EventHandler(this.tmrMain_Tick);

            // STATUS PANEL (right)
            this.pnlStatus.Location = new Point(560, 70);
            this.pnlStatus.Size = new Size(260, 520);
            this.pnlStatus.BackColor = Color.FromArgb(28, 28, 28);
            this.pnlStatus.BorderStyle = BorderStyle.FixedSingle;

            // SCORE
            this.lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblScore.ForeColor = Color.White;
            this.lblScore.Location = new Point(10, 12);
            this.lblScore.Size = new Size(240, 28);
            this.lblScore.Text = "Score: 0";

            // HIGH SCORE
            this.lblHighScore.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblHighScore.ForeColor = Color.LightGray;
            this.lblHighScore.Location = new Point(10, 44);
            this.lblHighScore.Size = new Size(240, 22);
            this.lblHighScore.Text = "High Score: 0";

            // LEVEL
            this.lblLevel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblLevel.ForeColor = Color.White;
            this.lblLevel.Location = new Point(10, 80);
            this.lblLevel.Size = new Size(240, 22);
            this.lblLevel.Text = "Level: 1";

            // LEVEL PROGRESS
            this.pbLevelProgress.Location = new Point(10, 110);
            this.pbLevelProgress.Size = new Size(236, 18);
            this.pbLevelProgress.Minimum = 0;
            this.pbLevelProgress.Maximum = 50;
            this.pbLevelProgress.Value = 0;

            // FOOD TYPE
            this.lblFoodType.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblFoodType.ForeColor = Color.White;
            this.lblFoodType.Location = new Point(10, 140);
            this.lblFoodType.Size = new Size(240, 22);
            this.lblFoodType.Text = "Food: Normal";

            // SOUND TOGGLE
            this.btnSoundToggle.Text = "Sound: On (S)";
            this.btnSoundToggle.FlatStyle = FlatStyle.Flat;
            this.btnSoundToggle.FlatAppearance.BorderSize = 0;
            this.btnSoundToggle.BackColor = Color.FromArgb(80, 180, 210);
            this.btnSoundToggle.ForeColor = Color.White;
            this.btnSoundToggle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnSoundToggle.Location = new Point(10, 180);
            this.btnSoundToggle.Size = new Size(120, 32);
            this.btnSoundToggle.Click += new EventHandler(this.btnSoundToggle_Click);

            // INSTRUCTIONS
            this.lblInstructions.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblInstructions.ForeColor = Color.LightGray;
            this.lblInstructions.Location = new Point(10, 230);
            this.lblInstructions.Size = new Size(236, 260);
            this.lblInstructions.Text = "Controls:\n- Arrow keys: Move\n- P: Pause/Resume\n- R: Restart\n- S: Toggle sound\nUse Settings to change colors and speed.";

            // Add status controls
            this.pnlStatus.Controls.Add(this.lblScore);
            this.pnlStatus.Controls.Add(this.lblHighScore);
            this.pnlStatus.Controls.Add(this.lblLevel);
            this.pnlStatus.Controls.Add(this.pbLevelProgress);
            this.pnlStatus.Controls.Add(this.lblFoodType);
            this.pnlStatus.Controls.Add(this.btnSoundToggle);
            this.pnlStatus.Controls.Add(this.lblInstructions);

            // FORM
            this.ClientSize = new Size(840, 680);
            this.BackColor = Color.FromArgb(12, 12, 12);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.pnlStatus);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);
            this.Text = "Snake Game — Upgraded";

            this.ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private DoubleBufferedPanel pnlMain;
        private Button btnStart;
        private Button btnPause;
        private Button btnSettings;
        private System.Windows.Forms.Timer tmrMain;

        // Status controls
        private Panel pnlStatus;
        private Label lblScore;
        private Label lblHighScore;
        private Label lblLevel;
        private ProgressBar pbLevelProgress;
        private Label lblFoodType;
        private Button btnSoundToggle;
        private Label lblInstructions;
    }
}
