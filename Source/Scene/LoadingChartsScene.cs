using Content.Components.Custom;
using Content.Screens;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using PopnSim.Utilities;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;

namespace PopnSim.Scenes;

public class LoadingChartsScene : Scene
{
    private ILogger<LoadingChartsScene> _logger = null!;
    private IChartService _chartService = null!;
    private string _songsDir = null!;
    private LoadChartsScreen _screen = null!;
    private TextRuntime _progressText = null!;
    private TextRuntime _fileText = null!;
    private TextRuntime _badChartsText = null!;
    private ProgressBar _progressBar = null!;
    private readonly ConcurrentQueue<LoadChartProgress> _pendingProgress = new();
    private Task _loadTask = null!;
    private bool _loadCompletionHandled;
    private int _totalCharts = 0;

    public override void Initialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<LoadingChartsScene>() ?? NullLogger<LoadingChartsScene>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>() ?? throw new InvalidOperationException("ChartService not found in services.");

        _songsDir = Game1.Paths.SongsDirectory;

        Game1.ExitOnEscape = true;

        base.Initialize();
    }

    public override void LoadContent()
    {
        _screen = new LoadChartsScreen();
        _screen.AddToRoot();

        var frame = _screen.LoadingFrame;
        _progressText = frame.ProgressText;
        _fileText = frame.FileText;
        _badChartsText = frame.BadChartsText;
        _progressBar = frame.ProgressBar;

        CheckSongsDir();
        SetMaxChartProgress();

        _loadTask = LoadChartsAsync();
    }

    public override void Update(GameTime gameTime)
    {
        LoadUpdate();

        Game1.GumUI.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Game1.GraphicsDevice.Clear(Color.Black);

        Game1.GumUI.Draw();
    }

    private void CheckSongsDir()
    {
        if (!Directory.Exists(_songsDir))
        {
            Directory.CreateDirectory(_songsDir);
        }

        _logger.LogInformation(_songsDir);
    }

    private void SetMaxChartProgress()
    {
        _totalCharts = _chartService.PrefetchChartCount(_songsDir);
        _progressText.Text = $"0 / {_totalCharts} (0%)";
    }

    private async Task LoadChartsAsync()
    {
        var progress = new Progress<LoadChartProgress>(value => _pendingProgress.Enqueue(value));
        await _chartService.LoadChartsAsync(_songsDir, progress);
    }

    private void LoadUpdate()
    {
        while (_pendingProgress.TryDequeue(out var value))
        {
            int percentage = _totalCharts == 0 ? 0 : (int)((float)value.ChartsLoaded / _totalCharts * 100);
            _progressBar.Percentage = percentage;
            _progressText.Text = $"{value.ChartsLoaded} / {_totalCharts} ({percentage}%)";
            _badChartsText.Text = $"(Bad Charts: {value.BadCharts})";
            _fileText.Text = value.ChartName;
        }

        if (!_loadCompletionHandled && _loadTask.IsCompleted)
        {
            _loadCompletionHandled = true;

            if (_loadTask.IsFaulted)
            {
                Exception exception = _loadTask.Exception?.GetBaseException()
                    ?? new Exception("Unknown error occurred while loading charts.");
                _logger.LogError(exception, "Error loading charts.");
                _fileText.Text = "Error loading charts.";
            }
            else if (_loadTask.IsCanceled)
            {
                _logger.LogWarning("Chart loading was canceled.");
                _fileText.Text = "Chart loading canceled.";
            }
            else
            {
                _logger.LogInformation("Charts loaded successfully.");
                Game1.ChangeScene(new TitleScene());
            }
        }
    }
}
