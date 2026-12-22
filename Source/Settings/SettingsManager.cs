using Microsoft.Extensions.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace PopnSim.Settings;

public class SettingsManager
{
    private readonly string _filePath;

    public GameSettings Current { get; private set; }

    public SettingsManager()
    {
        _filePath = Game1.Paths.SettingsFilePath;
        Load();
    }

    [MemberNotNull(nameof(Current))]
    public void Load()
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException($"Settings file not found at '{_filePath}'.");
        }

        var settings = new GameSettings();
        var config = new ConfigurationBuilder()
            .AddIniFile(_filePath, optional: false)
            .Build();

        config.Bind(settings);
        Current = settings;
    }
}
