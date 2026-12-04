using CsvHelper;
using System;

namespace PopnSim.Utilities;

public class Chart
{
    public ChartMetadata Metadata { get; init; }

    public Chart(string filePath)
    {
        Metadata = PmsParser.ParseChartMetadata(filePath);
    }

    public override string ToString()
    {
        return $"{Metadata.Title} by {Metadata.Artist} ({Metadata.Genre}) - Level {Metadata.Level}, Difficulty: {Metadata.Difficulty}, BPM: {Metadata.InitialBpm}, Total Recovery: {Metadata.TotalRecovery}";
    }
}
