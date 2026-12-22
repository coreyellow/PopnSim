using System;
using System.IO;

namespace PopnSim.Utilities;

public sealed class GamePaths
{
    private GamePaths(string settingsFilePath, string songsDirectory)
    {
        SettingsFilePath = settingsFilePath;
        SongsDirectory = songsDirectory;
    }

    public string SettingsFilePath { get; }

    public string SongsDirectory { get; }

    public static GamePaths Create()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string? resourcesDirectory = FindDirectory(baseDirectory, directory =>
            File.Exists(Path.Combine(directory, "Resources", "settings.ini")));

        if (resourcesDirectory is not null)
        {
            string sourceResources = Path.Combine(resourcesDirectory, "Resources");
            string songsDirectory = Path.Combine(sourceResources, "Songs");
            Directory.CreateDirectory(songsDirectory);
            return new GamePaths(Path.Combine(sourceResources, "settings.ini"), songsDirectory);
        }

        string? packageRoot = FindDirectory(baseDirectory, directory =>
            File.Exists(Path.Combine(directory, "settings.ini")) &&
            Directory.Exists(Path.Combine(directory, "Songs")));

        if (packageRoot is not null)
        {
            return new GamePaths(
                Path.Combine(packageRoot, "settings.ini"),
                Path.Combine(packageRoot, "Songs"));
        }

        throw new DirectoryNotFoundException(
            $"Could not locate the source Resources directory or package root from '{baseDirectory}'.");
    }

    private static string? FindDirectory(string startDirectory, Func<string, bool> match)
    {
        DirectoryInfo? directory = new(startDirectory);
        while (directory is not null)
        {
            if (match(directory.FullName))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
