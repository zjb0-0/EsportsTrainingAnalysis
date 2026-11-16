namespace EsportsTraining.Client.Core
{
    /// <summary>
    /// 通用点击指标计算（对应需求 6.2）。纯逻辑，不依赖场景、GameObject 或 Unity 引擎类型，便于独立测试。
    /// 规则与服务端 Domain/Rules/MetricsCalculator 保持一致。
    /// </summary>
    public struct TrainingMetrics
    {
        public int TotalClicks;
        public int ValidClicks;
        public int InvalidClicks;
        public double TotalClickFrequency;
        public double ValidClickFrequency;
        public double ValidClickRate;

        /// <summary>
        /// 计算点击指标。
        /// </summary>
        /// <param name="totalClicks">全部点击次数。</param>
        /// <param name="validClicks">有效点击次数。</param>
        /// <param name="effectiveTrainingSeconds">有效训练时间（秒）。</param>
        public static TrainingMetrics Calculate(int totalClicks, int validClicks, double effectiveTrainingSeconds)
        {
            TrainingMetrics metrics = new TrainingMetrics
            {
                TotalClicks = totalClicks,
                ValidClicks = validClicks,
                InvalidClicks = totalClicks - validClicks
            };

            metrics.TotalClickFrequency = effectiveTrainingSeconds > 0
                ? totalClicks / effectiveTrainingSeconds
                : 0;
            metrics.ValidClickFrequency = effectiveTrainingSeconds > 0
                ? validClicks / effectiveTrainingSeconds
                : 0;
            metrics.ValidClickRate = totalClicks > 0
                ? (double)validClicks / totalClicks
                : 0;
            return metrics;
        }
    }
}
