using System;

namespace PopnSim.Charting;

public class Chartset
{
    public ChartsetMetadata Metadata { get; init; }
    public Chart[] Charts { get; init; }

    public Chartset(ChartsetMetadata metadata, Chart[] charts)
    {
        Metadata = metadata;
        Charts = charts;
    }

    public override string ToString()
    {
        return $"Chartset: {Metadata.Artist} - {Metadata.Title}, " +
            $"Genre: {Metadata.Genre}, " +
            $"InitialBpm: {Metadata.InitialBpm}, Charting: {Charts.Length}";
    }
}
