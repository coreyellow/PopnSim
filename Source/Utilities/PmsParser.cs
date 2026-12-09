using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PopnSim.Charting;

namespace PopnSim.Utilities;

public static class PmsParser
{
    static PmsParser()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static (ChartsetMetadata, ChartMetadata) ParseChartFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' does not exist.");
        }

        string? title = null;
        string? artist = null;
        string? genre = null;
        double? initialBpm = null;
        uint? level = null;
        Difficulty? difficulty = null;
        float? totalRecovery = null;

        foreach (string line in File.ReadLines(filePath, Encoding.GetEncoding(932))) // Shift_JIS encoding
        {
            int separator = line.IndexOf(' ');
            if (separator < 0)
            {
                separator = line.IndexOf('\t');
            }

            if (separator < 0)
            {
                continue;
            }

            string key = line[..separator];
            string value = line[(separator + 1)..].Trim();

            switch (key)
            {
                case "#TITLE":
                    title = value;
                    break;
                case "#ARTIST":
                    artist = value;
                    break;
                case "#GENRE":
                    genre = value;
                    break;
                case "#BPM":
                    initialBpm = double.Parse(value);
                    break;
                case "#PLAYLEVEL":
                    level = uint.Parse(value);
                    break;
                case "#DIFFICULTY":
                    difficulty = Enum.Parse<Difficulty>(value, true);
                    break;
                case "#TOTAL":
                    totalRecovery = float.Parse(value);
                    break;
            }
        }

        return (
            new ChartsetMetadata(
                Required(title, filePath),
                Required(artist, filePath),
                Required(genre, filePath),
                Required(initialBpm, filePath)),
            new ChartMetadata(
                Required(level, filePath),
                Required(difficulty, filePath),
                Required(totalRecovery, filePath))
        );
    }

    private static T Required<T>(T? value, string filePath) where T : struct
    {
        return value ?? throw new InvalidDataException(
            $"Missing required field '{nameof(value)}' in PMS file '{filePath}'.");
    }

    private static string Required(string? value, string filePath)
    {
        return value ?? throw new InvalidDataException(
            $"Missing required field '{nameof(value)}' in PMS file '{filePath}'.");
    }
}
