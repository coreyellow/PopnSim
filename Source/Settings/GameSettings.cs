using Microsoft.Extensions.Logging;

namespace PopnSim.Settings;

public class GameSettings
{
    public DisplaySettings Display { get; set; } = new();
    public DebugSettings Debug { get; set; } = new();
}

public class DisplaySettings
{
    public int ResolutionWidth { get; set; } = 1280;
    public int ResolutionHeight { get; set; } = 720;
    public DisplayType DisplayType { get; set; } = DisplayType.Windowed;
    public bool VSync { get; set; } = true;
    public int FpsLimit { get; set; } = 60;
    public bool FpsCapped { get; set; } = true;
}

public class DebugSettings
{
    public LogLevel LogLevel { get; set; } = LogLevel.Information;
}
