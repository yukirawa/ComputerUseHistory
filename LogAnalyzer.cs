using System.Text;

namespace ComputerUseHistory
{
    // 集計結果を入れるための小さな箱
    public record AppUsageStats(string AppName, double TotalMinutes, double Percentage);

    public class LogAnalyzer
    {
        private readonly string _logDir;

        public LogAnalyzer()
        {
            _logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComputerUseHistory");
        }

        // 指定した日付のログを読み込んで、アプリごとの使用時間を集計するメソッド
        public List<AppUsageStats> GetDailySummary(DateTime date)
        {
            string path = Path.Combine(_logDir, $"Activity_{date:yyyyMMdd}.csv");
            if (!File.Exists(path)) return new List<AppUsageStats>();

            var logs = new List<ActivityLog>();

            // 1. CSV読み込み (低レベル処理)
            try
            {
                var lines = File.ReadAllLines(path, Encoding.UTF8);
                // 1行目はヘッダーなのでスキップ
                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(',');
                    if (parts.Length < 5) continue;

                    // CSVパース処理
                    // Start, End, Duration, App, Title
                    // 日付またぎの計算は簡易化のため省略し、Durationを信用する
                    if (double.TryParse(parts[2], out double duration))
                    {
                        logs.Add(new ActivityLog(
                            DateTime.Parse(parts[0]), // Start (日付情報がないので注意だが集計には使わない)
                            DateTime.Parse(parts[1]), // End
                            parts[3], // AppName
                            parts[4]  // Title
                        ));
                    }
                }
            }
            catch
            {
                return new List<AppUsageStats>(); // エラー時は空リスト
            }

            // 2. 集計処理 (LINQを使った高速集計)
            double totalTime = logs.Sum(x => x.DurationMinutes);
            if (totalTime == 0) return new List<AppUsageStats>();

            var summary = logs
                .GroupBy(x => x.AppName) // アプリ名でグループ化
                .Select(g => new
                {
                    Name = g.Key,
                    Sum = g.Sum(x => x.DurationMinutes)
                })
                .OrderByDescending(x => x.Sum) // 時間が長い順にソート
                .Select(x => new AppUsageStats(
                    x.Name,
                    x.Sum,
                    (x.Sum / totalTime) * 100 // 全体に占める割合(%)
                ))
                .ToList();

            return summary;
        }
    }
}