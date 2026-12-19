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

    private sealed class ProgressState
    {
        public int ChartsLoaded;
        public int BadCharts;
        public string ChartName = String.Empty;

        public LoadChartProgress Snapshot => new(ChartsLoaded, BadCharts, ChartName);
    }

    public ChartService(ILogger<ChartService> logger)
    {
        _logger = logger;
    }

    public int PrefetchChartCount(string songsDir)
    {
        ValidateDir(songsDir);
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
        ValidateDir(songsDir);

        Songs.Clear();
        TimeSpan reportInterval = TimeSpan.FromMilliseconds(20);
        Stopwatch stopwatch = Stopwatch.StartNew();
        ProgressState progressState = new();

        foreach (var packDir in Directory.GetDirectories(songsDir))
        {
            Chartpack chartpack = await LoadChartpackAsync(
                packDir,
                progressState,
                stopwatch,
                reportInterval,
                progress);

            Songs.Add(chartpack);
            Console.WriteLine(chartpack);
        }

        progressState.ChartName = String.Empty;
        progress?.Report(progressState.Snapshot);
    }

    private async Task<Chartpack> LoadChartpackAsync(
        string packDir,
        ProgressState progressState,
        Stopwatch stopwatch,
        TimeSpan reportInterval,
        IProgress<LoadChartProgress>? progress)
    {
        string packTitle = Path.GetFileName(packDir);
        List<Chartset> chartsets = [];

        foreach (var setDir in Directory.GetDirectories(packDir))
        {
            Chartset? chartset = await LoadChartsetAsync(
                setDir,
                packTitle,
                progressState,
                stopwatch,
                reportInterval,
                progress);

            if (chartset is not null)
            {
                chartsets.Add(chartset);
            }
        }

        return new Chartpack(packTitle, chartsets);
    }

    private async Task<Chartset?> LoadChartsetAsync(
        string setDir,
        string packTitle,
        ProgressState progressState,
        Stopwatch stopwatch,
        TimeSpan reportInterval,
        IProgress<LoadChartProgress>? progress)
    {
        string setTitle = Path.GetFileName(setDir);
        List<Chart> charts = new();
        ChartsetMetadata? chartsetMetadata = null;

        foreach (var chartFile in Directory.GetFiles(setDir, "*.pms"))
        {
            progressState.ChartName = GetChartName(chartFile);

            var parsedChart = await TryLoadChartAsync(chartFile, progressState);
            if (parsedChart is null)
            {
                continue;
            }

            charts.Add(parsedChart.Value.Chart);

            if (chartsetMetadata is null)
            {
                chartsetMetadata = parsedChart.Value.ChartsetMetadata;
            }

            if (!chartsetMetadata.Equals(parsedChart.Value.ChartsetMetadata))
            {
                throw new Exception($"Inconsistent chartset metadata found in chartset '{setTitle}' of chartpack '{packTitle}'.");
            }

            progressState.ChartsLoaded++;
            ReportProgressIfNeeded(progressState, stopwatch, reportInterval, progress);
        }

        if (chartsetMetadata is null)
        {
            _logger.LogWarning($"Warning: No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
            return null;
        }

        return new Chartset(setTitle, (ChartsetMetadata)chartsetMetadata, charts.ToArray());
    }

    private async Task<(ChartsetMetadata ChartsetMetadata, Chart Chart)?> TryLoadChartAsync(
        string chartFile,
        ProgressState progressState)
    {
        try
        {
            (ChartsetMetadata chartsetMetadata, ChartMetadata chartMetadata) =
                await PmsParser.ParseChartMetadataAsync(chartFile);

            return (chartsetMetadata, new Chart(chartFile, chartMetadata));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, $"Error parsing chart metadata for '{progressState.ChartName}'");
            progressState.BadCharts++;
            return null;
        }
    }

    private static string GetChartName(string chartFile)
    {
        char[] separators = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
        string[] chartFileParts = chartFile.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        return Path.Join(chartFileParts[^3], chartFileParts[^2], chartFileParts[^1]);
    }

    private static void ReportProgressIfNeeded(
        ProgressState progressState,
        Stopwatch stopwatch,
        TimeSpan reportInterval,
        IProgress<LoadChartProgress>? progress)
    {
        if (stopwatch.Elapsed < reportInterval)
        {
            return;
        }

        stopwatch.Restart();
        progress?.Report(progressState.Snapshot);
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

    private void ValidateDir(string dir)
    {
        if (!Directory.Exists(dir))
        {
            throw new DirectoryNotFoundException($"The directory '{dir}' does not exist.");
        }
    }
}
