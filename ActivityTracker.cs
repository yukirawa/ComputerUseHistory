using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Timer = System.Windows.Forms.Timer; // タイマーだけはWinFormsのものを使います

namespace ComputerUseHistory
{
    public class ActivityTracker
    {
        // --- WinAPI ---
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        [DllImport("user32.dll")] private static extern int GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // --- イベント ---
        // 画面側に「状況変わったよ！」と知らせるための通知機能
        public event Action<ActivityLog>? OnActivityUpdated;

        // --- 変数 ---
        private Timer _timer;
        private DateTime _currentStartTime;
        private string _currentProcess = "";
        private string _currentTitle = "";
        private readonly string _logDir;

        public ActivityTracker()
        {
            _logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComputerUseHistory");
            Directory.CreateDirectory(_logDir);

            _timer = new Timer { Interval = 1000 };
            _timer.Tick += (s, e) => Check();
        }

        public void Start()
        {
            _currentStartTime = DateTime.Now;
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
            SaveCurrentLog(); // 終了時に最後のログを保存
        }

        public string LogDirectory => _logDir; // フォルダパスを公開

        private void Check()
        {
            string newTitle = GetActiveWindowTitle();
            string newProcess = GetActiveProcessName();

            // 変化があったか？
            if (newProcess != _currentProcess || newTitle != _currentTitle)
            {
                SaveCurrentLog(); // 古い方を保存

                // 新しいタスクへ切り替え
                _currentProcess = newProcess;
                _currentTitle = newTitle;
                _currentStartTime = DateTime.Now;
            }

            // 現在進行中のタスク情報を画面に送る
            // (まだ保存はしないが、画面表示用にデータを作って投げる)
            var currentStatus = new ActivityLog(_currentStartTime, DateTime.Now, _currentProcess, _currentTitle);
            OnActivityUpdated?.Invoke(currentStatus);
        }

        private void SaveCurrentLog()
        {
            // 1秒未満のノイズは保存しない
            if (string.IsNullOrEmpty(_currentProcess) || (DateTime.Now - _currentStartTime).TotalSeconds < 1) return;

            var log = new ActivityLog(_currentStartTime, DateTime.Now, _currentProcess, _currentTitle);
            string path = Path.Combine(_logDir, $"Activity_{DateTime.Now:yyyyMMdd}.csv");

            try
            {
                bool isNew = !File.Exists(path);
                using var sw = new StreamWriter(path, true, Encoding.UTF8);
                if (isNew) sw.WriteLine("Start,End,Duration(min),App,Title");
                sw.WriteLine(log.ToCsvLine());
            }
            catch { /* 無視 */ }
        }

        // --- API Helper Methods ---
        private string GetActiveWindowTitle()
        {
            IntPtr hWnd = GetForegroundWindow();
            if (hWnd == IntPtr.Zero) return "";
            StringBuilder sb = new StringBuilder(256);
            if (GetWindowText(hWnd, sb, 256) > 0) return sb.ToString();
            return "";
        }

        private string GetActiveProcessName()
        {
            try
            {
                IntPtr hWnd = GetForegroundWindow();
                if (hWnd == IntPtr.Zero) return "";
                GetWindowThreadProcessId(hWnd, out uint pid);
                using var p = Process.GetProcessById((int)pid);
                return p.ProcessName;
            }
            catch { return "Unknown"; }
        }
    }
}