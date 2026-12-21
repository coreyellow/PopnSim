using Content.Screens;
using Gum.Forms.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;


namespace PopnSim.Scenes;

public class TitleScene : Scene
{
    private ILogger<TitleScene> _logger = null!;
    private TitleScreen _titleScreen = null!;

    public override void Initialize()
    {
        base.Initialize();

        var loggerFactory = Game1.Instance.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger<TitleScene>() ?? NullLogger<TitleScene>.Instance;

        Game1.ExitOnEscape = true;
    }

    public override void LoadContent()
    {
        _titleScreen = new TitleScreen();
        _titleScreen.AddToRoot();
    }

    public override void Update(GameTime gameTime)
    {
        _titleScreen.TitleText.Update(gameTime);
        _titleScreen.FpsCounter.Update(gameTime);

        Game1.GumUI.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Game1.GraphicsDevice.Clear(Color.Black);

        _titleScreen.FpsCounter.Draw(gameTime);

        Game1.GumUI.Draw();
    }


}
