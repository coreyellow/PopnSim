using System;
using System.Collections.Generic;

namespace PopnSim.Chart;

public class Chartpack
{
    public string Title { get; init; }
    public List<Chartset> Chartsets { get; set; }

    public Chartpack(string title, List<Chartset> chartsets)
	{
		Title = title;
		Chartsets = chartsets;
	}

    public override string ToString()
    {
        return $"Chartpack: {Title}, Chartsets: {Chartsets.Count}";
    }
}
