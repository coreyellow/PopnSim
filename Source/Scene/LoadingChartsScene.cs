using Content.Screens;
using Gum.Forms.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;

namespace PopnSim.Scenes;

public class LoadingChartsScene : Scene
{
    private ILogger<LoadingChartsScene> _logger = null!;
    private LoadChartsScreen _screen = null!;
    public override void Initialize()
    {
        base.Initialize();

        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<LoadingChartsScene>() ?? NullLogger<LoadingChartsScene>.Instance;

        Game1.ExitOnEscape = true;
    }

    public override void LoadContent()
    {
        _screen = new LoadChartsScreen();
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
