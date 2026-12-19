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

    private sealed class ChartLoadContext
    {
        public ProgressState ProgressState { get; } = new();
        public Stopwatch Stopwatch { get; } = Stopwatch.StartNew();
        public TimeSpan ReportInterval { get; } = TimeSpan.FromMilliseconds(20);
        public IProgress<LoadChartProgress>? Progress { get; }

        public ChartLoadContext(IProgress<LoadChartProgress>? progress)
        {
            Progress = progress;
        }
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
        ChartLoadContext context = new(progress);

        foreach (var packDir in Directory.GetDirectories(songsDir))
        {
            Chartpack chartpack = await LoadChartpackAsync(packDir, context);

            Songs.Add(chartpack);
            _logger.LogInformation($"Loaded {chartpack}");
        }

        context.ProgressState.ChartName = String.Empty;
        context.Progress?.Report(context.ProgressState.Snapshot);
    }

    private async Task<Chartpack> LoadChartpackAsync(string packDir, ChartLoadContext context)
    {
        string packTitle = Path.GetFileName(packDir);
        List<Chartset> chartsets = [];

        foreach (var setDir in Directory.GetDirectories(packDir))
        {
            Chartset? chartset = await LoadChartsetAsync(setDir, packTitle, context);

            if (chartset is not null)
            {
                chartsets.Add(chartset);
            }
        }

        return new Chartpack(packTitle, chartsets);
    }

    private async Task<Chartset?> LoadChartsetAsync(string setDir, string packTitle, ChartLoadContext context)
    {
        string setTitle = Path.GetFileName(setDir);
        List<Chart> charts = new();
        ChartsetMetadata? chartsetMetadata = null;

        foreach (var chartFile in Directory.GetFiles(setDir, "*.pms"))
        {
            context.ProgressState.ChartName = GetChartName(chartFile);

            var parsedChart = await TryLoadChartAsync(chartFile, context.ProgressState);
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

            context.ProgressState.ChartsLoaded++;
            ReportProgressIfNeeded(context);
        }

        if (chartsetMetadata is null)
        {
            _logger.LogWarning($"Warning: No valid charts found in chartset '{setTitle}' of chartpack '{packTitle}'.");
            return null;
        }

        return new Chartset(setTitle, (ChartsetMetadata)chartsetMetadata, charts.ToArray());
    }

    private async Task<(ChartsetMetadata ChartsetMetadata, Chart Chart)?> TryLoadChartAsync(string chartFile, ProgressState progressState)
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

    private static void ReportProgressIfNeeded(ChartLoadContext context)
    {
        if (context.Stopwatch.Elapsed < context.ReportInterval)
        {
            return;
        }

        context.Stopwatch.Restart();
        context.Progress?.Report(context.ProgressState.Snapshot);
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
