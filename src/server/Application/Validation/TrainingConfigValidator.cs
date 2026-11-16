using EsportsTrainingAnalysis.Contracts;

namespace EsportsTrainingAnalysis.Application.Validation;

/// <summary>训练参数校验（决策 1 的取值范围；需求 4.2、4.3）。</summary>
public static class TrainingConfigValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(TrainingConfigDto config)
    {
        var errors = new Dictionary<string, string[]>();

        if (config.EndMode == EndMode.Countdown)
        {
            if (config.CountdownSeconds is < 30 or > 300)
            {
                errors[nameof(config.CountdownSeconds)] = new[] { "倒计时模式时长须在 30–300 秒之间。" };
            }
        }
        else
        {
            if (config.TargetCount is < 20 or > 1000)
            {
                errors[nameof(config.TargetCount)] = new[] { "目标数量须在 20–1000 之间。" };
            }
        }

        if (config.TargetSizeRatio is < 0.04 or > 0.20)
        {
            errors[nameof(config.TargetSizeRatio)] = new[] { "目标尺寸比例须在 0.04–0.20 之间。" };
        }

        if (config.AreaX is < 0 or > 1 || config.AreaY is < 0 or > 1)
        {
            errors[nameof(config.AreaX)] = new[] { "区域位置归一化坐标须在 0–1 之间。" };
        }

        if (config.AreaWidth is < 0.2 or > 1.0 || config.AreaHeight is < 0.2 or > 1.0)
        {
            errors[nameof(config.AreaWidth)] = new[] { "区域宽高须在 0.2–1.0 之间。" };
        }

        if (config.Mode == TrainingMode.MovingTarget)
        {
            if (config.TargetSpeedPxPerSec is < 40 or > 300)
            {
                errors[nameof(config.TargetSpeedPxPerSec)] = new[] { "移动靶速度须在 40–300 px/s 之间。" };
            }

            if (config.SampleFrequencyHz is < 5 or > 30)
            {
                errors[nameof(config.SampleFrequencyHz)] = new[] { "采样频率须在 5–30 Hz 之间。" };
            }
        }

        if (config.Mode == TrainingMode.ReactionTarget && config.ReactionHideMs is < 0 or > 3000)
        {
            errors[nameof(config.ReactionHideMs)] = new[] { "隐藏时间须在 0–3000 毫秒之间。" };
        }

        return errors;
    }
}
