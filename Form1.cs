using System.Diagnostics;

namespace ComputerUseHistory
{
    public partial class Form1 : Form
    {
        private ActivityTracker _tracker;
        private Label _lblStatus;

        // ★追加: 常駐用のアイコンとメニュー
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _contextMenu;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            SetupTrayIcon(); // ★追加: トレイアイコンの準備

            _tracker = new ActivityTracker();
            _tracker.OnActivityUpdated += UpdateDisplay;
            _tracker.Start();
        }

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

        // --- トレイアイコンの設定 (ここが常駐のキモ) ---
        private void SetupTrayIcon()
        {
            // メニューを作る
            _contextMenu = new ContextMenuStrip();
            _contextMenu.Items.Add("分析画面を開く", null, (s, e) => ShowAnalysis());
            _contextMenu.Items.Add("バーの表示/非表示", null, (s, e) => ToggleBar());
            _contextMenu.Items.Add("-"); // 区切り線
            _contextMenu.Items.Add("終了", null, (s, e) => ExitApp());

            // アイコンを作る
            _notifyIcon = new NotifyIcon();
            _notifyIcon.Icon = SystemIcons.Application; // とりあえず標準アイコン(あとで好きな画像にできます)
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "Computer Use History (記録中)";
            _notifyIcon.ContextMenuStrip = _contextMenu;

            // アイコンをダブルクリックしたら分析画面を出す
            _notifyIcon.DoubleClick += (s, e) => ShowAnalysis();
        }

        private void ShowAnalysis()
        {
            var analysisWindow = new AnalysisForm();
            analysisWindow.Show();
            analysisWindow.Activate(); // 最前面に持ってくる
        }

        private void ToggleBar()
        {
            if (this.Visible) this.Hide();
            else this.Show();
        }

        private void ExitApp()
        {
            _notifyIcon.Visible = false; // アイコンを消す
            _tracker.Stop(); // 記録終了
            Application.Exit(); // 本当にアプリを終了する
        }

        // --- UI設定 ---
        private void SetupUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.TopMost = true;
            this.ShowInTaskbar = false; // タスクバーには出さない(トレイにあるから)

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

            // ★変更: ×ボタンは「隠す」だけにする
            btnClose.Click += (s, e) => this.Hide();

            this.Controls.Add(btnClose);

            this.DoubleClick += (s, e) => ShowAnalysis();
        }

        // ★重要: Windows終了時以外の「閉じる」操作をキャンセルして常駐させる
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Windowsのシャットダウンじゃなければ
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // 終了をキャンセル
                this.Hide();     // 隠すだけ
            }
            base.OnFormClosing(e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}