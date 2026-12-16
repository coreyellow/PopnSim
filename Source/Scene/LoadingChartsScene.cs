using Content.Components.Custom;
using Content.Screens;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using PopnSim.Utilities;
using System;
using System.IO;

namespace PopnSim.Scenes;

public class LoadingChartsScene : Scene
{
    private ILogger<LoadingChartsScene> _logger = null!;
    private IChartService _chartService = null!;
    private string _songsDir = Path.Combine(AppContext.BaseDirectory, "Songs");
    private LoadChartsScreen _screen = null!;
    private TextRuntime _progressText = null!;
    private TextRuntime _fileText = null!;
    private ProgressBar _progressBar = null!;

    public override void Initialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<LoadingChartsScene>() ?? NullLogger<LoadingChartsScene>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>() ?? throw new InvalidOperationException("ChartService not found in services.");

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
        _progressBar = frame.ProgressBar;

        CheckSongsDir();
        SetMaxChartProgress();
    }

    public override void Update(GameTime gameTime)
    {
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
        var totalCharts = _chartService.PrefetchChartCount(_songsDir);
        _progressText.Text = $"0 / {totalCharts} (0%)";
    }
}
