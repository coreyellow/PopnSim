using System;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using PopnSim.Chart;

namespace PopnSim.Utilities;

public static class ChartLoader
{
    public static void LoadCharts(string songsDirectory)
    {
        if (!Directory.Exists(songsDirectory))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDirectory}' does not exist.");
        }

        foreach (var packDirectory in Directory.GetDirectories(songsDirectory))
        {
            string packTitle = Path.GetFileName(packDirectory);
            Console.WriteLine($"Loading chartpack: {packTitle}");
            foreach (var setDirectory in Directory.GetDirectories(packDirectory))
            {
                string setTitle = Path.GetFileName(setDirectory);
                Console.WriteLine($"    Loading chartset: {setTitle}");
                foreach (var chartFile in Directory.GetFiles(setDirectory, "*.pms"))
                {
                    Console.WriteLine($"        Loading chart: {Path.GetFileName(chartFile)}");
                }
            }
        }
    }
}
