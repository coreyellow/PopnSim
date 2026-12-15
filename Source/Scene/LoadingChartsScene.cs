using Content.Components.Custom;
using Content.Screens;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using System.IO;

namespace PopnSim.Scenes;

public class LoadingChartsScene : Scene
{
    private ILogger<LoadingChartsScene> _logger = null!;
    private LoadChartsScreen _screen = null!;
    private TextRuntime _progressText = null!;
    private TextRuntime _fileText = null!;
    private ProgressBar _progressBar = null!;

    public override void Initialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<LoadingChartsScene>() ?? NullLogger<LoadingChartsScene>.Instance;

        Game1.ExitOnEscape = true;

        base.Initialize();
    }

    public override void LoadContent()
    {
        _screen = new LoadChartsScreen();
        _screen.AddToRoot();

        var frame = _screen.LoadingFrame;
        _progressText = frame.ProgressText;
        _fileText = frame.FileText;
        _progressBar = frame.ProgressBar;

        _logger.LogInformation(Directory.GetCurrentDirectory());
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
