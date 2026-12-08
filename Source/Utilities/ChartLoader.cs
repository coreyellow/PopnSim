using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class ChartLoader
{
    public static void LoadCharts(string songsDirectory)
    {
        if (!Directory.Exists(songsDirectory))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDirectory}' does not exist.");
        }

        List<Chartpack> songs = [];

        // Iterate through packs
        foreach (var packDirectory in Directory.GetDirectories(songsDirectory))
        {
            string packTitle = Path.GetFileName(packDirectory);
            Console.WriteLine($"Loading chartpack: {packTitle}");

            List<Chartset> chartsets = [];

            // Iterate through sets
            foreach (var setDirectory in Directory.GetDirectories(packDirectory))
            {
                string setTitle = Path.GetFileName(setDirectory);
                Console.WriteLine($"    Loading chartset: {setTitle}");

                List<Chart> charts = [];

                // Iterate through charts
                foreach (var chartFile in Directory.GetFiles(setDirectory, "*.pms"))
                {
                    Console.WriteLine($"        Loading chart: {Path.GetFileName(chartFile)}");
                }
            }

            Chartpack chartpack = new Chartpack(packTitle, chartsets);
            songs.Add(chartpack);
        }
    }
}
