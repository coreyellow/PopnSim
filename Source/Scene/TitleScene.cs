using Content.Screens;
using Gum.Forms.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using MonoGame.Extended;


namespace PopnSim.Scenes;

public class TitleScene : Scene
{
    private FramesPerSecondCounter _fpsCounter = null!;
    private ILogger<TitleScene> _logger = null!;
    private TitleScreen _titleScreen = null!;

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
    }

    public override void Update(GameTime gameTime)
    {
        _fpsCounter.Update(gameTime);

        _titleScreen.TitleText.Update(gameTime);

        Game1.GumUI.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        _fpsCounter.Draw(gameTime);
        Game1.GraphicsDevice.Clear(Color.Black);

        _titleScreen.FpsCounterText.Text = $"FPS: {_fpsCounter.FramesPerSecond}";

        Game1.GumUI.Draw();
    }


}
