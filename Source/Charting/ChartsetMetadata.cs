namespace PopnSim.Charting;

public readonly struct ChartsetMetadata(
    string title,
    string artist,
    string? genre,
    double initialBpm
)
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
}
