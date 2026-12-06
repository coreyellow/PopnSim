using System;

namespace PopnSim.Chart;

public class Chartpack
{
    public string Title { get; init; }
    public Chartset[] Chartsets { get; init; }

    public Chartpack(string title, Chartset[] chartsets)
	{
		Title = title;
		Chartsets = chartsets;
	}
}
