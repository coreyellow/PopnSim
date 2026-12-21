using System;
using System.IO;

namespace PopnSim.Settings;

public class SettingsManager
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "settings.ini");

    public GameSettings Current { get; private set; }

    public SettingsManager()
    {

    }
}
