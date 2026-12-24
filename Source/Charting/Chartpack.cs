using System.Collections.Generic;
using System.Linq;

namespace PopnSim.Charting;

public class Chartpack
{
    public string Title { get; init; }
    public List<Chartset> Chartsets { get; set; }

    public Chartpack(string title, List<Chartset> chartsets)
    {
        Title = title;
        Chartsets = chartsets;
    }

    public int CountChartsets()
    {
        return Chartsets.Count;
    }

    public int CountCharts()
    {
        return Chartsets.Sum(chartset => chartset.Charts.Length);
    }

    public override string ToString()
    {
        return $"Chartpack: {Title}, Chartsets: {Chartsets.Count}, Total Charts: {CountCharts()}";
    }
}
