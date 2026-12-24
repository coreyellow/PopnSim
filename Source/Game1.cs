using Gum;
using Gum.DataTypes;
using Microsoft.Extensions.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PopnSim.Input;
using PopnSim.Scenes;
using PopnSim.Settings;
using PopnSim.Utilities;
using System;

namespace PopnSim;

public class Game1 : Microsoft.Xna.Framework.Game
{
    internal static Game1 s_instance = null!;

    /// <summary>
    /// Gets a reference to the Game1 instance.
    /// </summary>
    public static Game1 Instance => s_instance;

    /// <summary>
    /// The scene that is currently active and being updated/drawn.
    /// </summary>
    private static Scene? s_activeScene;

    /// <summary>
    /// The next scene to switch to on a scene transition.
    /// </summary>
    private static Scene? s_nextScene;

    /// <summary>
    /// Gets the graphics device manager to control the presentation of graphics.
    /// </summary>
    public static GraphicsDeviceManager Graphics { get; private set; } = null!;

    /// <summary>
    /// Gets the graphics device used to create graphical resources and perform primitive rendering.
    /// </summary>
    public static new GraphicsDevice GraphicsDevice { get; private set; } = null!;

    /// <summary>
    /// Gets the reference for Gum's API.
    /// </summary>
    public static GumService GumUI => GumService.Default;

    /// <summary>
    /// Gets the loaded Gum project that contains the UI definitions for the game.
    /// </summary>
    public static GumProjectSave GumProject { get; private set; } = null!;

    /// <summary>
    /// Gets the sprite batch used for all 2D rendering.
    /// </summary>
    public static SpriteBatch SpriteBatch { get; private set; } = null!;

    /// <summary>
    /// Gets the content manager used to load global assets.
    /// </summary>
    public static new ContentManager Content { get; private set; } = null!;

    /// <summary>
    /// Gets a reference to the input management system.
    /// </summary>
    public static InputManager Input { get; private set; } = null!;

    /// <summary>
    /// Gets or Sets a value that indicates if the game should exit when the esc key on the keyboard is pressed.
    /// </summary>
    public static bool ExitOnEscape { get; set; }

    /// <summary>
    /// Gets the paths used by the game.
    /// </summary]
    public static GamePaths Paths { get; private set; } = null!;

    /// <summary>
    /// Gets the settings manager used to load and manage game settings.
    /// </summary>
    public static SettingsManager Settings { get; private set; } = null!;
    private static ILogger<Game1> _logger = null!;

    public Game1()
    {
        // Ensure that multiple cores are not created.
        if (s_instance != null)
        {
            throw new InvalidOperationException($"Only a single Game instance can be created");
        }

        // Store reference to engine for global member access.
        s_instance = this;

        Paths = GamePaths.Create();
        Settings = new SettingsManager();

        var loggerFactory = Microsoft.Extensions.Logging.LoggerFactory.Create(builder =>
            builder
                .SetMinimumLevel(Settings.Current.Debug.LogLevel)
                .AddSimpleConsole(options =>
                {
                    options.SingleLine = true;
                    options.TimestampFormat = "[HH:mm:ss.fff] ";
                })
        );

        _logger = loggerFactory.CreateLogger<Game1>();

        Services.AddService(loggerFactory);
        Services.AddService<IChartService>(new ChartService(
            loggerFactory.CreateLogger<ChartService>()
        ));

        Graphics = new GraphicsDeviceManager(this);

        HandleDisplayType();
        Window.AllowUserResizing = true;

        TargetElapsedTime = HandleFps();

        Content = base.Content;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        Graphics.ApplyChanges();

        ExitOnEscape = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
        GraphicsDevice = base.GraphicsDevice;
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        Input = new InputManager();

        string gumProjectPath = "GumProject/GumProject.gumj";
        GumProject = GumUI.Initialize(this, gumProjectPath) ??
            throw new InvalidOperationException($"Failed to initialize GumProject from path: {gumProjectPath}");
        GumUI.LoadAnimations();
        GumUI.EnableExpandToWindow();

        ChangeScene(new LoadingChartsScene());
        //ChangeScene(new TitleScene());
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update();

        // Exit the game if Escape key (Keyboard) is pressed.
        if (ExitOnEscape && Input.Keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        if (s_nextScene != null) { TransitionScene(); }

        s_activeScene?.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        s_activeScene?.Draw(gameTime);

        base.Draw(gameTime);
    }

    public static void ChangeScene(Scene next)
    {
        if (s_activeScene != next) { s_nextScene = next; }
    }

    private static void TransitionScene()
    {
        if (s_activeScene != null)
        {
            s_activeScene.Dispose();
            _logger.LogDebug("Disposed scene: {SceneType}", s_activeScene.GetType().Name);
        }

        GC.Collect();
        _logger.LogDebug("GC Collection");

        s_activeScene = s_nextScene;
        s_nextScene = null;

        GumService.Default.Root.Children.Clear();
        _logger.LogDebug("Cleared Gum Root Children");

        if (s_activeScene != null)
        {
            s_activeScene.Initialize();
            _logger.LogDebug("Initialized scene: {SceneType}", s_activeScene.GetType().Name);
        }
    }

    private static void HandleDisplayType()
    {
        var displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;

        switch (Settings.Current.Display.DisplayType)
        {
            case DisplayType.Windowed:
                Graphics.PreferredBackBufferWidth = Settings.Current.Display.ResolutionWidth;
                Graphics.PreferredBackBufferHeight = Settings.Current.Display.ResolutionHeight;
                Graphics.IsFullScreen = false;
                Instance.Window.IsBorderless = false;
                break;
            case DisplayType.Fullscreen:
                Graphics.PreferredBackBufferWidth = displayMode.Width;
                Graphics.PreferredBackBufferHeight = displayMode.Height;
                Graphics.IsFullScreen = true;
                Instance.Window.IsBorderless = false;
                break;
            case DisplayType.Borderless:
                Graphics.PreferredBackBufferWidth = displayMode.Width;
                Graphics.PreferredBackBufferHeight = displayMode.Height;
                Graphics.IsFullScreen = true;
                Instance.Window.IsBorderless = true;
                break;
        }
    }

    private static TimeSpan HandleFps()
    {
        Graphics.SynchronizeWithVerticalRetrace = Settings.Current.Display.VSync;
        Instance.IsFixedTimeStep = Settings.Current.Display.FpsCapped;
        return TimeSpan.FromSeconds(1.0 / Settings.Current.Display.FpsLimit);
    }
}
