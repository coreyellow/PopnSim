using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PopnSim;
using PopnSim.Scenes;
using System;

namespace Content.Screens;

partial class TitleScreen
{
    private ILogger<TitleScreen> _logger = null!;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<TitleScreen>() ?? NullLogger<TitleScreen>.Instance;

        PlayButton.Click += HandlePlayClicked;
        OptionsButton.Click += HandleOptionsClicked;
        ExitButton.Click += HandleExitClicked;

        OptionsWindow.CloseButton.Click += HandleOptionsClosedClicked;
    }

    private void HandlePlayClicked(object? sender, EventArgs e)
    {
        _logger.LogInformation("Play button clicked.");
        Game1.ChangeScene(new SongSelectScene());
    }

    private void HandleOptionsClicked(object? sender, EventArgs e)
    {
        _logger.LogInformation("Options button clicked.");
        OptionsWindow.X = 0;
        OptionsWindow.Y = 0;
        OptionsWindow.IsVisible = true;
    }

    private void HandleExitClicked(object? sender, EventArgs e)
    {
        _logger.LogInformation("Exit button clicked.");
        Game1.Instance.Exit();
    }

    private void HandleOptionsClosedClicked(object? sender, EventArgs e)
    {
        _logger.LogInformation("Options window closed.");
        OptionsWindow.IsVisible = false;
    }
}
