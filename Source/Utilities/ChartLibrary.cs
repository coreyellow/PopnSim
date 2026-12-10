using System;
using System.Collections.Generic;
using System.IO;
using System.Resources;
using Microsoft.Xna.Framework.Graphics;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class ChartLibrary
{
    public static List<Chartpack> Songs { get; private set; } = new List<Chartpack>();

    public static void LoadCharts(string songsDirectory)
    {
        if (!Directory.Exists(songsDirectory))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDirectory}' does not exist.");
        }

        Songs.Clear();

        // Iterate through packs
        foreach (var packDirectory in Directory.GetDirectories(songsDirectory))
        {
            string packTitle = Path.GetFileName(packDirectory);
            List<Chartset> chartsets = [];

            // Iterate through sets
            foreach (var setDirectory in Directory.GetDirectories(packDirectory))
            {
                string setTitle = Path.GetFileName(setDirectory);
                List<Chart> charts = [];
                ChartsetMetadata? csMeta = null;

                // Iterate through charts
                foreach (var chartFile in Directory.GetFiles(setDirectory, "*.pms"))
                {
                    (ChartsetMetadata tempCsMeta, ChartMetadata cMeta) = PmsParser.ParseChartMetadata(chartFile);
                    Chart chart = new Chart(chartFile, cMeta);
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
                }

                if (csMeta is null)
                {
                    throw new Exception($"No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
                }

                Chartset chartset = new Chartset(setTitle, (ChartsetMetadata) csMeta, charts.ToArray());
                chartsets.Add(chartset);
            }

            Chartpack chartpack = new Chartpack(packTitle, chartsets);
            Songs.Add(chartpack);

            Console.WriteLine(chartpack);
        }
    }

    public static void LoadChartNotes(Chartset chartset, ref Chart chart)
    {
        if (chart.NotesLoaded)
        {
            return;
        }
        List<Note> notes = PmsParser.ParseChartNotes(chart.Filepath, chartset.Metadata.InitialBpm);
        chart.Notes = notes;
        chart.NotesLoaded = true;
    }
}
