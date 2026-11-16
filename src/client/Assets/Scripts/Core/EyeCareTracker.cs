namespace EsportsTraining.Client.Core
{
    /// <summary>
    /// 护眼与连续训练时长管理（需求 9.1、决策 6）。纯逻辑，可独立测试。
    /// 规则与服务端 EyeCareTracker 保持一致。
    /// </summary>
    public sealed class EyeCareTracker
    {
        public const int DefaultThresholdSeconds = 30 * 60;
        public const int MinThresholdSeconds = 15 * 60;
        public const int MaxThresholdSeconds = 60 * 60;
        public const int RequiredRestSeconds = 5 * 60;
        public const int CloseResetSeconds = 5 * 60;

        public int ThresholdSeconds { get; private set; }
        public double AccumulatedSeconds { get; private set; }
        public double RestedSeconds { get; private set; }

        public EyeCareTracker(int? thresholdSeconds = null)
        {
            ThresholdSeconds = thresholdSeconds ?? DefaultThresholdSeconds;
            ValidateThreshold(ThresholdSeconds);
        }

        public void SetThreshold(int thresholdSeconds)
        {
            ValidateThreshold(thresholdSeconds);
            ThresholdSeconds = thresholdSeconds;
        }

        private static void ValidateThreshold(int thresholdSeconds)
        {
            if (thresholdSeconds < MinThresholdSeconds || thresholdSeconds > MaxThresholdSeconds)
            {
                throw new System.ArgumentOutOfRangeException(nameof(thresholdSeconds), "休息触发频率须在 15–60 分钟之间。");
            }
        }

        public void AddTraining(double seconds)
        {
            if (seconds < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(seconds), "训练时长不能为负。");
            }

            AccumulatedSeconds += seconds;
        }

        public bool NeedsRest
        {
            get { return AccumulatedSeconds >= ThresholdSeconds && RestedSeconds < RequiredRestSeconds; }
        }

        public void RecordRest(double seconds)
        {
            if (seconds < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(seconds), "休息时长不能为负。");
            }

            RestedSeconds += seconds;
            if (RestedSeconds >= RequiredRestSeconds)
            {
                Reset();
            }
        }

        public void ResumeAfterClose(double closedSeconds)
        {
            if (closedSeconds > CloseResetSeconds)
            {
                Reset();
            }
        }

        private void Reset()
        {
            AccumulatedSeconds = 0;
            RestedSeconds = 0;
        }
    }
}
