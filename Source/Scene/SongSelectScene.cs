using Content.Screens;
using Gum.Forms.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;

namespace PopnSim.Scenes;

public class SongSelectScene : Scene
{
    private ILogger<SongSelectScene> _logger = null!;
    private SongSelectScreen _screen = null!;

    public override void Initialize()
    {
        base.Initialize();

        var loggerFactory = Game1.Instance.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
        _logger = loggerFactory?.CreateLogger<SongSelectScene>() ?? NullLogger<SongSelectScene>.Instance;

        Game1.ExitOnEscape = false;
    }

    public override void LoadContent()
    {
        _screen = new Content.Screens.SongSelectScreen();
        _screen.AddToRoot();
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
}
