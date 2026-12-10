namespace PopnSim.Charting;

public readonly struct ChartMetadata(uint? level, Difficulty? difficulty, float? totalRecovery)
{
    /// <summary>
    /// The level of difficulty of the chart (1-50).
    /// </summary>
    public readonly uint? Level = level;

    /// <summary>
    /// The difficulty of the chart relative to other charts.
    /// </summary>
    public readonly Difficulty? Difficulty = difficulty;

    /// <summary>
    /// Represents the total recovery value of the chart, which determines how quickly the gauge recovers on hitting perfect notes.
    /// A low value means the gauge recovers slowly, while a high value means it recovers quickly.
    /// </summary>
    public readonly float? TotalRecovery = totalRecovery;
}
