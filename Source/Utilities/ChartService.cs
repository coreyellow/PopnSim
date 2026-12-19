using Microsoft.Extensions.Logging;
using PopnSim.Charting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace PopnSim.Utilities;

public class ChartService : IChartService
{
    private readonly ILogger<ChartService> _logger;
    public List<Chartpack> Songs { get; private set; } = new List<Chartpack>();

    public ChartService(ILogger<ChartService> logger)
    {
        _logger = logger;
    }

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
        TimeSpan reportInterval = TimeSpan.FromMilliseconds(20);
        Stopwatch stopwatch = Stopwatch.StartNew();

        LoadChartProgress progressStats = new LoadChartProgress
        {
            ChartsLoaded = 0,
            BadCharts = 0,
            ChartName = String.Empty
        };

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

                    char[] separators = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
                    string[] chartFileParts = chartFile.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    progressStats.ChartName = Path.Join(chartFileParts[^3], chartFileParts[^2], chartFileParts[^1]);

                    try
                    {
                        (tempCsMeta, cMeta) = await PmsParser.ParseChartMetadataAsync(chartFile);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.Message, $"Error parsing chart metadata for '{progressStats.ChartName}'");
                        progressStats.BadCharts++;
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

                    progressStats.ChartsLoaded++;

                    if (stopwatch.Elapsed >= reportInterval)
                    {
                        stopwatch.Restart();
                        progress?.Report(progressStats);
                    }
                }

                if (csMeta is null)
                {
                    _logger.LogWarning($"Warning: No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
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

        progressStats.ChartName = String.Empty;
        progress?.Report(progressStats);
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
