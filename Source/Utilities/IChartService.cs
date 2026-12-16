using PopnSim.Charting;
using System.Collections.Generic;

namespace PopnSim.Utilities;

public interface IChartService
{
    List<Chartpack> Songs { get; }

    int PrefetchChartCount(string songsDirectory);
    void LoadCharts(string songsDirectory);
    void LoadChartNotes(Chartset chartset, ref Chart chart);
}
