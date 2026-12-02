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
using System.ComponentModel;


namespace PopnSim.Scenes;

public class TitleScene : Scene
{
    private static readonly int ANIMATION_DURATION = 2;
    private FramesPerSecondCounter _fpsCounter;
    private ILogger<TitleScene> _logger;
    private TitleScreen _titleScreen;
    private TextRuntime[] _titleTextArray;

    public override void Initialize()
    {
        base.Initialize();

        var loggerFactory = Game1.Instance.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger<TitleScene>() ?? NullLogger<TitleScene>.Instance;

        Game1.ExitOnEscape = true;

        _fpsCounter = new FramesPerSecondCounter();
        _titleTextArray =
        [
            _titleScreen.TitleText.TitleText1,
            _titleScreen.TitleText.TitleText2,
            _titleScreen.TitleText.TitleText3,
            _titleScreen.TitleText.TitleText4,
            _titleScreen.TitleText.TitleText5,
            _titleScreen.TitleText.TitleText6,
            _titleScreen.TitleText.TitleText7,
            _titleScreen.TitleText.TitleText8
        ];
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

        // Title text wave animation
        for (int i = 0; i < _titleTextArray.Length; i++)
        {
            var text = _titleTextArray[i];
            text.Y = (float)(Math.Sin((gameTime.TotalGameTime.TotalSeconds + i * 0.2) * Math.PI * 2 / ANIMATION_DURATION) * 10);
        }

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
