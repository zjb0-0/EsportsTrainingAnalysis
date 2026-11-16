namespace EsportsTraining.Client.Core
{
    /// <summary>session 状态（对应契约 SessionStatus，需求 3.3）。</summary>
    public enum SessionState
    {
        InProgress = 0,
        Valid = 1,
        Local = 2,
        Invalid = 3,
        Uploaded = 4
    }

    /// <summary>失效原因（对应契约 InvalidReason，决策记录 决策 4）。</summary>
    public enum InvalidReason
    {
        None = 0,
        Paused = 1,
        Aborted = 2,
        InvalidConfig = 3,
        DataCorrupted = 4
    }

    /// <summary>
    /// 客户端本地 session 状态判定。规则与服务端 SessionRules 一致：
    /// 暂停即无效；断网或非标准参数记为本地成绩；其余为有效成绩。
    /// </summary>
    public static class SessionStatusResolver
    {
        public static SessionState Resolve(
            bool wasPaused,
            bool wasOnline,
            bool isStandardMode,
            bool hasValidResult,
            out InvalidReason reason)
        {
            if (!hasValidResult)
            {
                reason = InvalidReason.Aborted;
                return SessionState.Invalid;
            }

            if (wasPaused)
            {
                reason = InvalidReason.Paused;
                return SessionState.Invalid;
            }

            if (!wasOnline || !isStandardMode)
            {
                reason = InvalidReason.None;
                return SessionState.Local;
            }

            reason = InvalidReason.None;
            return SessionState.Valid;
        }
    }
}
