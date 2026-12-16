using PopnSim.Charting;
using System;
using System.Collections.Generic;
using System.IO;

namespace PopnSim.Utilities;

public class ChartService : IChartService
{
    public List<Chartpack> Songs { get; private set; } = new List<Chartpack>();

    public int PrefetchChartCount(string songsDir)
    {
        if (!Directory.Exists(songsDir))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDir}' does not exist.");
        }
        int chartCount = 0;

        foreach (var packDir in Directory.GetDirectories(songsDir))
        {
            foreach (var setDir in Directory.GetDirectories(packDir))
            {
                chartCount += Directory.GetFiles(setDir, "*.pms").Length;
            }
        }
        return chartCount;
    }

    public void LoadCharts(string songsDir)
    {
        if (!Directory.Exists(songsDir))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDir}' does not exist.");
        }

        Songs.Clear();

        // Iterate through packs
        foreach (var packDir in Directory.GetDirectories(songsDir))
        {
            string packTitle = Path.GetFileName(packDir);
            List<Chartset> chartsets = [];

            // Iterate through sets
            foreach (var setDir in Directory.GetDirectories(packDir))
            {
                string setTitle = Path.GetFileName(setDir);
                List<Chart> charts = [];
                ChartsetMetadata? csMeta = null;

                // Iterate through charts
                foreach (var chartFile in Directory.GetFiles(setDir, "*.pms"))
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

                Chartset chartset = new Chartset(setTitle, (ChartsetMetadata)csMeta, charts.ToArray());
                chartsets.Add(chartset);
            }

            Chartpack chartpack = new Chartpack(packTitle, chartsets);
            Songs.Add(chartpack);

            Console.WriteLine(chartpack);
        }
    }

    public void LoadChartNotes(Chartset chartset, ref Chart chart)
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
