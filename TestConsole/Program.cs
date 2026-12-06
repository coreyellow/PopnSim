using System;
using PopnSim.Utilities;
using PopnSim.Chart;

namespace TestConsole;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Directory.GetCurrentDirectory());
        ChartLoader.LoadCharts("../../../../Songs");
    }
}

