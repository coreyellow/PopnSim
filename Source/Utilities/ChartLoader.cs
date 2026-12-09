using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class ChartLoader
{
    public static List<Chartpack> LoadCharts(string songsDirectory)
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
                ChartsetMetadata? csMeta = null;

                // Iterate through charts
                foreach (var chartFile in Directory.GetFiles(setDirectory, "*.pms"))
                {
                    (ChartsetMetadata tempCsMeta, ChartMetadata cMeta) = PmsParser.ParseChartFile(chartFile);
                    Chart chart = new Chart(cMeta);
                    charts.Add(chart);

                    // Set the chartset metadata from the first chart in the set
                    if (csMeta is null)
                    {
                        csMeta = tempCsMeta;
                    }

                    // Ensure that the chartset metadata is consistent across all charts in the set
                    if (csMeta is not null && !csMeta.Equals(tempCsMeta))
                    {
                        throw new Exception($"Inconsistent chartset metadata found in chartset '{setTitle}' of chartpack '{packTitle}'.");
                    }
                    Console.WriteLine($"        Loaded chart: {chart}");
                }

                if (csMeta is null)
                {
                    throw new Exception($"No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
                }

                Chartset chartset = new Chartset((ChartsetMetadata) csMeta, charts.ToArray());
                chartsets.Add(chartset);

                Console.WriteLine($"    {chartset}");
            }

            Chartpack chartpack = new Chartpack(packTitle, chartsets);
            songs.Add(chartpack);

            Console.WriteLine(chartpack);
        }

        return songs;
    }
}
