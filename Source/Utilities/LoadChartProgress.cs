using System;

namespace PopnSim.Utilities;

public readonly struct LoadChartProgress
{
    public int ChartsLoaded { get; }
    public int BadCharts { get; }
    public string ChartName { get; }

    public LoadChartProgress(int chartsLoaded, int badCharts, string chartName)
    {
        ChartsLoaded = chartsLoaded;
        BadCharts = badCharts;
        ChartName = chartName;
    }
}
