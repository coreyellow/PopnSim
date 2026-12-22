namespace PopnSim.Settings;

public class GameSettings
{
    public int ResolutionWidth { get; set; } = 1280;
    public int ResolutionHeight { get; set; } = 720;
    public DisplayType DisplayType { get; set; } = DisplayType.Windowed;
    public bool VSync { get; set; } = true;
    public int FpsLimit { get; set; } = 240;
    public bool FpsCapped { get; set; } = true;

}
