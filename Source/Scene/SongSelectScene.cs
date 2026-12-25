using Content.Screens;
using Gum.Forms.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using PopnSim.Utilities;
using System;

namespace PopnSim.Scenes;

public class SongSelectScene : Scene
{
    private ILogger<SongSelectScene> _logger = null!;
    private SongSelectScreen _screen = null!;
    private IChartService _chartService = null!;

    public override void Initialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger<SongSelectScene>() ?? NullLogger<SongSelectScene>.Instance;

        _logger.LogDebug("Initializing SongSelectScene");

        _chartService = Game1.Instance.Services.GetService<IChartService>()
            ?? throw new InvalidOperationException("IChartService not found in service provider.");

        Game1.ExitOnEscape = false;

        base.Initialize();
    }

    public override void LoadContent()
    {
        _logger.LogDebug("Loading content for SongSelectScene");

        _screen = new Content.Screens.SongSelectScreen();
        _logger.LogDebug("Created SongSelectScreen instance");
        _screen.AddToRoot();

        _logger.LogDebug("Loaded content for SongSelectScene");
    }

    public override void Update(GameTime gameTime)
    {
        _screen.FpsCounter.Update(gameTime);

        Game1.GumUI.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Game1.GraphicsDevice.Clear(Color.Black);

        _screen.FpsCounter.Draw(gameTime);

        Game1.GumUI.Draw();
    }
}
