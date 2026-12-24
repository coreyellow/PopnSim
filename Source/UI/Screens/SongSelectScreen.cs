using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PopnSim;
using PopnSim.Scenes;

namespace Content.Screens;

partial class SongSelectScreen
{
    private ILogger<SongSelectScreen> _logger = null!;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<SongSelectScreen>() ?? NullLogger<SongSelectScreen>.Instance;

        BackButton.Click += HandleBackClicked;
    }

    private void HandleBackClicked(object? sender, System.EventArgs e)
    {
        _logger.LogInformation("Back button clicked.");
        Game1.ChangeScene(new TitleScene());
    }
}
