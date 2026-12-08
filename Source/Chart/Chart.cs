using CsvHelper;
using System;
using PopnSim.Utilities;

namespace PopnSim.Charting;

public class Chart
{
    public ChartMetadata Metadata { get; init; }

    public Chart(string filePath)
    {
        Metadata = PmsParser.ParseChartMetadata(filePath);
    }

    public override string ToString()
    {
        return $"Level {Metadata.Level}, " +
            $"Difficulty: {Metadata.Difficulty}, " +
            $"Total Recovery: {Metadata.TotalRecovery}";
    }
}
