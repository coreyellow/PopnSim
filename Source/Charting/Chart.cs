using CsvHelper;
using System;
using PopnSim.Utilities;

namespace PopnSim.Charting;

public class Chart
{
    public ChartMetadata Metadata { get; init; }

    public Chart(ChartMetadata metadata)
    {
        Metadata = metadata;
    }

    public override string ToString()
    {
        return $"Level {Metadata.Level}, " +
            $"Difficulty: {Metadata.Difficulty}, " +
            $"Total Recovery: {Metadata.TotalRecovery}";
    }
}
