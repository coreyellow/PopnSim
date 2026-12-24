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

        // Ini file gets priority
        config.Bind(settings);

        Current = settings;
        UpdateSettingsFile();
    }

    /// <summary>
    /// If settings.ini doesn't exist, generate one based on the GameSettings class
    /// </summary>
    private void CreateDefaultSettingsFile()
    {
        using var writer = new StreamWriter(_filePath);

        GameSettings defaultSettings = new GameSettings();
        Type gameSettings = typeof(GameSettings);
        PropertyInfo[] gameSettingsProps = gameSettings.GetProperties();

        foreach (PropertyInfo prop in gameSettingsProps)
        {
            writer.WriteLine($"[{prop.Name}]");

            object? sectionInstance = prop.GetValue(defaultSettings);
            Type sectionSettings = prop.PropertyType;
            PropertyInfo[] sectionSettingsProps = sectionSettings.GetProperties();
            foreach (PropertyInfo propSetting in sectionSettingsProps)
            {
                object? defaultValue = propSetting.GetValue(sectionInstance);
                writer.WriteLine($"{propSetting.Name}={defaultValue}");
            }

            writer.WriteLine();
        }
    }

    /// <summary>
    /// Overwrite settings.ini while also keeping existing settings intact
    /// </summary>
    private void UpdateSettingsFile()
    {
        using var writer = new StreamWriter(_filePath);

        Type gameSettings = typeof(GameSettings);
        PropertyInfo[] gameSettingsProps = gameSettings.GetProperties();
        foreach (PropertyInfo prop in gameSettingsProps)
        {
            writer.WriteLine($"[{prop.Name}]");

            object? sectionInstance = prop.GetValue(Current);
            Type sectionSettings = prop.PropertyType;
            PropertyInfo[] sectionSettingsProps = sectionSettings.GetProperties();
            foreach (PropertyInfo propSetting in sectionSettingsProps)
            {
                object? value = propSetting.GetValue(sectionInstance);
                writer.WriteLine($"{propSetting.Name}={value}");
            }
            writer.WriteLine();
        }
    }
}
