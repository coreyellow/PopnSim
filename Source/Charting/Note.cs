using System;

namespace PopnSim.Charting;

public readonly struct Note
{
    /// <summary>
    /// The time in milliseconds at which the note occurs after the start of the chart.
    /// </summary>
    public readonly uint Time { get; init; }

    /// <summary>
    /// The lane in which the note occurs.
    /// </summary>
    public readonly uint Lane { get; init; }

    /// <summary>
    /// The keysound file associated with the note.
    /// </summary>
    public readonly string? KeysoundFile { get; init; }
}
