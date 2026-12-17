using PopnSim.Charting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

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

    public async Task LoadChartsAsync(string songsDir, IProgress<LoadChartProgress>? progress = null)
    {
        if (!Directory.Exists(songsDir))
        {
            throw new DirectoryNotFoundException($"The directory '{songsDir}' does not exist.");
        }

        Songs.Clear();
        int loadedCharts = 0;
        TimeSpan reportInterval = TimeSpan.FromMilliseconds(20);
        Stopwatch stopwatch = Stopwatch.StartNew();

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
                    ChartsetMetadata tempCsMeta;
                    ChartMetadata cMeta;

                    try
                    {
                        (tempCsMeta, cMeta) = await PmsParser.ParseChartMetadataAsync(chartFile);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing chart metadata for '{chartFile}': {ex.Message}");
                        continue;
                    }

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

                    loadedCharts++;

                    if (stopwatch.Elapsed >= reportInterval)
                    {
                        stopwatch.Restart();

                        char[] separators = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
                        string[] chartFileParts = chartFile.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        progress?.Report(new LoadChartProgress
                        {
                            ChartsLoaded = loadedCharts,
                            // (Pack/Set/Chart.pms)
                            ChartName = Path.Join(chartFileParts[^3], chartFileParts[^2], chartFileParts[^1])
                        });
                    }
                }

                if (csMeta is null)
                {
                    Console.WriteLine($"Warning: No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
                    //throw new Exception($"No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
                }
                else
                {
                    Chartset chartset = new Chartset(setTitle, (ChartsetMetadata)csMeta, charts.ToArray());
                    chartsets.Add(chartset);
                }
            }

            Chartpack chartpack = new Chartpack(packTitle, chartsets);
            Songs.Add(chartpack);

            Console.WriteLine(chartpack);
        }

        progress?.Report(new LoadChartProgress
        {
            ChartsLoaded = loadedCharts,
            ChartName = String.Empty
        });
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
