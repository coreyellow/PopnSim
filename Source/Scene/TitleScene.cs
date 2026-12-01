using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MonoGame.Extended;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Content.Screens;

using PopnSim;
using PopnSim.Utilities;
using Gum.Wireframe;


namespace PopnSim.Scenes;

public class TitleScene : Scene
{
    private FramesPerSecondCounter _fpsCounter;
    private ILogger<TitleScene> _logger;
    private TitleScreen _titleScreen;

    public override void Initialize()
    {
        base.Initialize();

        var loggerFactory = Game1.Instance.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger<TitleScene>() ?? NullLogger<TitleScene>.Instance;

        Game1.ExitOnEscape = true;

        _fpsCounter = new FramesPerSecondCounter();
    }

    public override void LoadContent()
    {
        _titleScreen = new TitleScreen();
        _titleScreen.AddToRoot();

        _titleScreen.PlayButton.Click += HandlePlayClicked;
        _titleScreen.OptionsButton.Click += HandleOptionsClicked;
        _titleScreen.ExitButton.Click += HandleExitClicked;

        _titleScreen.OptionsWindow.CloseButton.Click += HandleOptionsClosedClicked;
    }

    public override void Update(GameTime gameTime)
    {
        _fpsCounter.Update(gameTime);
        Game1.GumUI.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        _fpsCounter.Draw(gameTime);
        Game1.GraphicsDevice.Clear(Color.Black);

        _titleScreen.FpsCounterText.Text = $"FPS: {_fpsCounter.FramesPerSecond}";

        Game1.GumUI.Draw();
    }

    private void HandlePlayClicked(object sender, EventArgs e)
    {
        _logger.LogInformation("Play button clicked.");
    }

    private void HandleOptionsClicked(object sender, EventArgs e)
    {
        _logger.LogInformation("Options button clicked.");
        _titleScreen.OptionsWindow.X = 0;
        _titleScreen.OptionsWindow.Y = 0;
        _titleScreen.OptionsWindow.IsVisible = true;
    }

    private void HandleExitClicked(object sender, EventArgs e)
    {
        _logger.LogInformation("Exit button clicked.");
        Game1.Instance.Exit();
    }

    private void HandleOptionsClosedClicked(object sender, EventArgs e)
    {
        _logger.LogInformation("Options window closed.");
        _titleScreen.OptionsWindow.IsVisible = false;
    }
}
