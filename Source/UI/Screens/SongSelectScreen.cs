using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PopnSim;
using PopnSim.Scenes;
using PopnSim.Utilities;
using System;

namespace Content.Screens;

partial class SongSelectScreen
{
    private ILogger<SongSelectScreen> _logger = null!;
    private IChartService _chartService = null!;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<SongSelectScreen>() ?? NullLogger<SongSelectScreen>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>()
            ?? throw new InvalidOperationException("IChartService not found in service provider.");

        BackButton.Click += HandleBackClicked;
    }

    private void HandleBackClicked(object? sender, System.EventArgs e)
    {
        _logger.LogInformation("Back button clicked.");
        Game1.ChangeScene(new TitleScene());
    }
}
