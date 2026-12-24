using Microsoft.Extensions.Configuration;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;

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
            CreateDefaultSettingsFile();
        }

        var settings = new GameSettings();
        var config = new ConfigurationBuilder()
            .AddIniFile(_filePath, optional: false)
            .Build();

        config.Bind(settings);
        Current = settings;
    }

    /// <summary>
    /// If settings.ini doesn't exist, generate one based on the GameSettings class
    /// </summary>
    private void CreateDefaultSettingsFile()
    {
        using var writer = new StreamWriter(_filePath);

        GameSettings defaultSettings = new GameSettings();
        Type gameSettings = typeof(GameSettings);
        PropertyInfo[] gameSettingsProperties = gameSettings.GetProperties();

        foreach (PropertyInfo prop in gameSettingsProperties)
        {
            writer.WriteLine($"[{prop.Name}]");

            object? defaultPropSettings = prop.GetValue(defaultSettings);
            Type propSettings = prop.PropertyType;
            PropertyInfo[] propSettingsProperties = propSettings.GetProperties();
            foreach (PropertyInfo propSetting in propSettingsProperties)
            {
                object? defaultValue = propSetting.GetValue(defaultPropSettings);
                writer.WriteLine($"{propSetting.Name}={defaultValue}");
            }

            writer.WriteLine();
        }
    }
}
