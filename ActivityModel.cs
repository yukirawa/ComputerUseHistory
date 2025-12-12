namespace ComputerUseHistory
{
    // データを入れるだけの軽量な箱（レコード型）
    public record ActivityLog(
        DateTime StartTime,
        DateTime EndTime,
        string AppName,
        string WindowTitle
    )
    {
        // 経過時間を計算するプロパティ
        public double DurationMinutes => (EndTime - StartTime).TotalMinutes;

        // CSV形式に変換するメソッド
        public string ToCsvLine()
        {
            var safeTitle = WindowTitle.Replace(",", " ").Replace("\"", "").Replace("\r", "").Replace("\n", "");
            return $"{StartTime:HH:mm:ss},{EndTime:HH:mm:ss},{DurationMinutes:F1},{AppName},{safeTitle}";
        }
    }
}