using System;
using System.IO;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class PmsParser
{
    public static ChartMetadata ParseChartMetadata(string filePath)
    {
        int level = 0;
        Difficulty difficulty = Difficulty.Custom;
        float totalRecovery = 0;

        foreach (string line in File.ReadLines(filePath))
        {
            if (line.StartsWith("#TITLE"))
            {
                string title = line[6..].Trim();
            }
            else if (line.StartsWith("#ARTIST"))
            {
                string artist = line[7..].Trim();
            }
            else if (line.StartsWith("#GENRE"))
            {
                string genre = line[6..].Trim();
            }
            else if (line.StartsWith("#BPM"))
            {
                double initialBpm = double.Parse(line[4..].Trim());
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

        return new ChartMetadata(level, difficulty, totalRecovery);
    }
}
