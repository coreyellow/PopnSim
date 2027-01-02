using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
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

        if (SongWheel.IsInitialized)
        {
            ChartInfo.InitializeFrom(SongWheel);
            DifficultyBoxRow.InitializeFrom(SongWheel);
        }
        else
        {
            SongWheel.Initialized += (_, _) =>
            {
                ChartInfo.InitializeFrom(SongWheel);
                DifficultyBoxRow.InitializeFrom(SongWheel);
            };
        }
    }

    public void Update(GameTime gameTime)
    {
        FpsCounter.Update(gameTime);
        SongWheel.UpdateAnimations(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        FpsCounter.Draw(gameTime);
    }

    private void HandleBackClicked(object? sender, System.EventArgs e)
    {
        _logger.LogInformation("Back button clicked.");
        Game1.ChangeScene(new TitleScene());
    }
}
