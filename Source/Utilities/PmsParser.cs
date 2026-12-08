using System;
using System.IO;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class PmsParser
{
    public static (ChartsetMetadata, ChartMetadata) ParseChartFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' does not exist.");
        }

        string title = "";
        string artist = "";
        string genre = "";
        double initialBpm = 0;
        int level = 0;
        Difficulty difficulty = Difficulty.Custom;
        float totalRecovery = 0;

        foreach (string line in File.ReadLines(filePath))
        {
            if (line.StartsWith("#TITLE"))
            {
                title = line[6..].Trim();
            }
            else if (line.StartsWith("#ARTIST"))
            {
                artist = line[7..].Trim();
            }
            else if (line.StartsWith("#GENRE"))
            {
                genre = line[6..].Trim();
            }
            else if (line.StartsWith("#BPM"))
            {
                initialBpm = double.Parse(line[4..].Trim());
            }
            else if (line.StartsWith("#PLAYLEVEL"))
            {
                level = int.Parse(line[10..].Trim());
            }
            else if (line.StartsWith("#DIFFICULTY"))
            {
                difficulty = Enum.Parse<Difficulty>(line[11..].Trim(), true);
            }
            else if (line.StartsWith("#TOTAL"))
            {
                totalRecovery = float.Parse(line[9..].Trim());
            }
        }

        return (
            new ChartsetMetadata(title, artist, genre, initialBpm),
            new ChartMetadata(level, difficulty, totalRecovery)
        );
    }
}
