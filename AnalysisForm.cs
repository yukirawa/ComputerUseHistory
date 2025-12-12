namespace ComputerUseHistory
{
    public partial class AnalysisForm : Form
    {
        private LogAnalyzer _analyzer;

        public AnalysisForm()
        {
            InitializeComponent();
            _analyzer = new LogAnalyzer();

            // デザイン調整 (表の設定など)
            SetupGrid();

            // ボタンが押されたら読み込む設定
            btnLoad.Click += (s, e) => LoadData();
        }

        private void SetupGrid()
        {
            // DataGridViewの見た目を少し良くする設定
            gridStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridStats.RowHeadersVisible = false; // 左端の▼みたいなのを消す
            gridStats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStats.ReadOnly = true;
        }

        private void LoadData()
        {
            // 1. 低レイヤー(AI作成)に「今日のデータくれ」と命令
            var stats = _analyzer.GetDailySummary(DateTime.Now);

            // 2. 合計時間を計算してラベル表示
            double totalMin = stats.Sum(x => x.TotalMinutes);
            TimeSpan ts = TimeSpan.FromMinutes(totalMin);
            lblTotal.Text = $"本日の合計: {ts.Hours}時間 {ts.Minutes}分";

            // 3. データをUI(ゆきらわさん作成)に流し込む
            // リストをそのまま表にバインドします
            gridStats.DataSource = stats;

            // 列の名前を日本語に変える
            if (gridStats.Columns["AppName"] != null) gridStats.Columns["AppName"].HeaderText = "アプリ名";
            if (gridStats.Columns["TotalMinutes"] != null) gridStats.Columns["TotalMinutes"].HeaderText = "時間(分)";
            if (gridStats.Columns["Percentage"] != null) gridStats.Columns["Percentage"].HeaderText = "割合(%)";
        }
    }
}