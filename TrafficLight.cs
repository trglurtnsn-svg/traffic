using System;

/// <summary>
/// 4 талт уулзварын гэрлэн дохио.
/// Фазууд: ХУ_Ногоон → ХУ_Шар → ЗБ_Ногоон → ЗБ_Шар → давтана
/// (ХУ = Хойд-Урд, ЗБ = Зүүн-Баруун)
/// Ухаалгаг горимыг дэмжинэ (нэмэлт #1).
/// </summary>
public enum LightPhase
{
    NS_Green,
    NS_Yellow,
    EW_Green,
    EW_Yellow
}

public class TrafficLight
{
    public LightPhase Phase { get; private set; }
    public int RemainingTime { get; private set; }

    public int GreenDuration { get; set; } = 10;
    public int YellowDuration { get; set; } = 3;

    // Ухаалгаг горимын тохиргоо
    public bool SmartMode { get; set; } = false;
    public int MinGreen { get; set; } = 5;
    public int MaxGreen { get; set; } = 20;

    public TrafficLight(int green = 10, int yellow = 3)
    {
        GreenDuration = green;
        YellowDuration = yellow;
        Phase = LightPhase.NS_Green;
        RemainingTime = GreenDuration;
    }

    public bool IsGreen(int direction)
    {
        if (Phase == LightPhase.NS_Green)
            return direction == 0 || direction == 2;
        if (Phase == LightPhase.EW_Green)
            return direction == 1 || direction == 3;
        return false;
    }

    public string GetStateString()
    {
        return Phase switch
        {
            LightPhase.NS_Green  => "ХУ НОГООН",
            LightPhase.NS_Yellow => "ХУ ШАР   ",
            LightPhase.EW_Green  => "ЗБ НОГООН",
            LightPhase.EW_Yellow => "ЗБ ШАР   ",
            _ => "ТОДОРХОЙГҮЙ"
        };
    }

    /// <summary>
    /// 1 секунд урагшлуулна. Ухаалгаг тохируулгад дарааллын уртыг дамжуулна.
    /// </summary>
    public void Tick(int nsQueueLen = 0, int ewQueueLen = 0)
    {
        RemainingTime--;
        if (RemainingTime > 0) return;

        switch (Phase)
        {
            case LightPhase.NS_Green:
                Phase = LightPhase.NS_Yellow;
                RemainingTime = YellowDuration;
                break;
            case LightPhase.NS_Yellow:
                Phase = LightPhase.EW_Green;
                RemainingTime = ComputeGreen(ewQueueLen, nsQueueLen);
                break;
            case LightPhase.EW_Green:
                Phase = LightPhase.EW_Yellow;
                RemainingTime = YellowDuration;
                break;
            case LightPhase.EW_Yellow:
                Phase = LightPhase.NS_Green;
                RemainingTime = ComputeGreen(nsQueueLen, ewQueueLen);
                break;
        }
    }

    private int ComputeGreen(int activeLen, int oppositeLen)
    {
        if (!SmartMode)
            return GreenDuration;

        int g = GreenDuration;
        if (activeLen > oppositeLen + 3)
            g = Math.Min(MaxGreen, GreenDuration + (activeLen - oppositeLen));
        else if (activeLen < oppositeLen - 3)
            g = Math.Max(MinGreen, GreenDuration - (oppositeLen - activeLen));

        return Math.Clamp(g, MinGreen, MaxGreen);
    }

    public void Reset()
    {
        Phase = LightPhase.NS_Green;
        RemainingTime = GreenDuration;
    }

    public void SetTimings(int green, int yellow)
    {
        GreenDuration = green;
        YellowDuration = yellow;
    }
}
