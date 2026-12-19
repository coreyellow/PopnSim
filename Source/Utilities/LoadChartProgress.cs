using System;

namespace PopnSim.Utilities;

public struct LoadChartProgress
{
    public int ChartsLoaded { get; set; } = 0;
    public int BadCharts { get; set; } = 0;
    public string ChartName { get; set; } = String.Empty;

    public LoadChartProgress() { }
}
