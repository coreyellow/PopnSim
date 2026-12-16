using PopnSim.Charting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PopnSim.Utilities;

public interface IChartService
{
    List<Chartpack> Songs { get; }

    int PrefetchChartCount(string songsDirectory);
    Task LoadChartsAsync(string songsDirectory, IProgress<int>? progress = null);
    void LoadChartNotes(Chartset chartset, ref Chart chart);
}
