namespace PopnSim.Utilities;

public readonly struct ChartMetadata(string title, string artist, string? genre, double initialBpm, int? level, Difficulty? difficulty, float? totalRecovery)
{
    /// <summary>
    /// The title of the chart's song.
    /// </summary>
    public readonly string Title = title;

    /// <summary>
    /// The artist of the chart's song.
    /// </summary>
    public readonly string Artist = artist;

    /// <summary>
    /// The genre of the chart's song.
    /// </summary>
    public readonly string? Genre = genre;

    /// <summary>
    /// The initial BPM of the chart's song.
    /// </summary>
    public readonly double InitialBpm = initialBpm;

    /// <summary>
    /// The level of difficulty of the chart (1-50).
    /// </summary>
    public readonly int? Level = level;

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
