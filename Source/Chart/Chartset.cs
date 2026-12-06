using System;

namespace PopnSim.Chart;

public class Chartset
{
    public ChartsetMetadata Metadata { get; init; }
    public Chart[] Charts { get; init; }

    public Chartset(ChartsetMetadata metadata, Chart[] charts)
    {
        Metadata = metadata;
        Charts = charts;
    }
}
