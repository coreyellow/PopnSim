using CsvHelper;
using System;
using PopnSim.Utilities;
using System.Collections.Generic;

namespace PopnSim.Charting;

public class Chart
{
    public string Filepath { get; init; }
    public ChartMetadata Metadata { get; init; }
    public List<Note> Notes { get; set; }

    /// <summary>
    /// Checks if notes are loaded in the chart.
    /// </summary>
    public bool NotesLoaded { get; set; }
    public Chart(string filepath, ChartMetadata metadata)
    {
        Filepath = filepath;
        Metadata = metadata;
        Notes = new List<Note>();
        NotesLoaded = false;
    }

    public override string ToString()
    {
        return $"Level {Metadata.Level}, " +
            $"Difficulty: {Metadata.Difficulty}, " +
            $"Total Recovery: {Metadata.TotalRecovery}";
    }
}
