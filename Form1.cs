using System.Diagnostics;

namespace ComputerUseHistory
{
    public partial class Form1 : Form
    {
        // ロジック担当者を雇う
        private ActivityTracker _tracker;
        private Label _lblStatus;

        public Form1()
        {
            InitializeComponent();
            SetupUI();

            // トラッカー（ロジック）の生成と準備
            _tracker = new ActivityTracker();

            // 「ロジックから報告が来たら画面を更新する」設定
            _tracker.OnActivityUpdated += UpdateDisplay;

            // 監視開始
            _tracker.Start();
        }

        // 画面から「報告」を受け取って表示を更新するメソッド
        private void UpdateDisplay(ActivityLog log)
        {
            if (_lblStatus.InvokeRequired)
            {
                _lblStatus.Invoke(() => UpdateDisplay(log));
                return;
            }

            TimeSpan duration = log.EndTime - log.StartTime;
            string displayTitle = log.WindowTitle.Length > 60 ? log.WindowTitle.Substring(0, 60) + "..." : log.WindowTitle;

            _lblStatus.Text = $"[{duration:hh\\:mm\\:ss}]  {log.AppName} : {displayTitle}";
        }

        private void SetupUI()
        {
            // --- 見た目の設定 ---
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.TopMost = true;
            this.ShowInTaskbar = false;
            int w = Screen.PrimaryScreen?.Bounds.Width ?? 1920;
            this.Size = new Size(w, 24);
            this.Location = new Point(0, 0);

            _lblStatus = new Label();
            _lblStatus.AutoSize = true;
            _lblStatus.ForeColor = Color.LightGray;
            _lblStatus.Font = new Font("Yu Gothic UI", 10F, FontStyle.Regular);
            _lblStatus.Location = new Point(5, 3);
            this.Controls.Add(_lblStatus);

            Button btnClose = new Button { Text = "×", FlatStyle = FlatStyle.Flat, ForeColor = Color.Gray, Size = new Size(30, 24), Location = new Point(w - 30, 0) };
            btnClose.FlatAppearance.BorderSize = 0;

            // 終了ボタンが押されたら
            btnClose.Click += (s, e) => {
                _tracker.Stop(); // ロジック側に「終わるよ」と伝える
                this.Close();
            };
            this.Controls.Add(btnClose);

            // ★分析画面を開く機能★
            this.DoubleClick += (s, e) => {
                var analysisWindow = new AnalysisForm();
                analysisWindow.Show();
            };
        }

        // ★今回追加した部分★
        // エラーを消すためのメソッドです（中身は空でOK）
        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}