using CsvHelper;
using System;
using PopnSim.Utilities;
using System.Collections.Generic;

namespace PopnSim.Charting;

public class Chart
{
    public ChartMetadata Metadata { get; init; }
    public List<Note> Notes { get; set; }

    /// <summary>
    /// Checks if notes are loaded in the chart.
    /// </summary>
    public bool IsLoaded { get; private set; }
    public Chart(ChartMetadata metadata)
    {
        Metadata = metadata;
        Notes = new List<Note>();
        IsLoaded = false;
    }

    public override string ToString()
    {
        return $"Level {Metadata.Level}, " +
            $"Difficulty: {Metadata.Difficulty}, " +
            $"Total Recovery: {Metadata.TotalRecovery}";
    }
}
