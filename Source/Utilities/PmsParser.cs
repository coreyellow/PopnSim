using PopnSim.Charting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PopnSim.Utilities;

public static class PmsParser
{
    static PmsParser()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static async Task<(ChartsetMetadata, ChartMetadata)> ParseChartMetadataAsync(string filePath)
    {
        // TODO: Implement a fallback for Shift_JIS decoder failures when reading PMS files.
        // [koubo2329] chart fails because of lines that do not decode new lines correctly.
        // Log a warning and try to read the file with a concatenation fix.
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

        foreach (string line in await File.ReadAllLinesAsync(filePath, Encoding.GetEncoding(932))) // Shift_JIS encoding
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
                    initialBpm = double.Parse(value, CultureInfo.InvariantCulture);
                    break;
                case "#PLAYLEVEL":
                    level = uint.Parse(value, CultureInfo.InvariantCulture);
                    break;
                case "#DIFFICULTY":
                    difficulty = Enum.Parse<Difficulty>(value, true);
                    break;
                case "#TOTAL":
                    totalRecovery = float.Parse(value, CultureInfo.InvariantCulture);
                    break;
            }
        }

        // #DIFFICULTY might be missing
        // Fall back to looking at the file name for difficulty if it's not present in the PMS file
        difficulty ??= GetDifficultyByFilename(filePath);

        return (
            new ChartsetMetadata(
                Required(title, "#TITLE", filePath),
                Required(artist, "#ARTIST", filePath),
                genre,
                Required(initialBpm, "#BPM", filePath)),
            new ChartMetadata(
                Required(level, "#PLAYLEVEL", filePath),
                Required(difficulty, "#DIFFICULTY", filePath),
                Required(totalRecovery, "#TOTAL", filePath))
        );
    }

    public static List<Note> ParseChartNotes(string filePath, double initialBpm)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' does not exist.");
        }

        List<Note> notes = new List<Note>();
        Dictionary<string, string> wavDict = GetWavDict(filePath);

        // Match if:
        // Line starts with "#"
        // Followed by three digits (Group 1)
        // Followed by two digits (Group 2)
        // Followed by a colon
        // Followed by the rest of the line (Group 3)
        var regex = new Regex(@"^#(\d{3})(\d{2}):(.+)$");

        uint currMeasure = 0;
        uint currMeasureLength = 4; // Default measure length in beats
        double currBpm = initialBpm;
        double currMeasureTime = CalculateMeasureTime(currMeasureLength, currBpm);
        double currStartingTimestamp = 0;

        foreach (string line in File.ReadAllLines(filePath, Encoding.GetEncoding(932)))
        {
            var match = regex.Match(line);
            if (!match.Success)
            {
                continue;
            }

            uint measure = uint.Parse(match.Groups[1].Value);
            string channel = match.Groups[2].Value;
            string rest = match.Groups[3].Value;

            if (measure != currMeasure)
            {
                // Shift starting timestamp by the time of the measures that have passed
                // currMeasureTime is being multiplied by the number of measures that have passed to account for gaps
                currStartingTimestamp += currMeasureTime * (measure - currMeasure);
                currMeasure = measure;
                currMeasureTime = CalculateMeasureTime(currMeasureLength, currBpm);
            }

            uint? lane = channel switch
            {
                "11" => 1,
                "12" => 2,
                "13" => 3,
                "14" => 4,
                "15" => 5,
                "22" => 6,
                "23" => 7,
                "24" => 8,
                "25" => 9,
                _ => null
            };

            switch (channel)
            {
                case "02": // Time signature change
                    double measureLengthMult = double.Parse(rest);
                    currMeasureLength = (uint)(4 * measureLengthMult);
                    currMeasureTime = CalculateMeasureTime(currMeasureLength, currBpm);
                    break;
                case "03": // BPM change
                    currBpm = (double)Convert.ToInt32(rest, 16); // Convert from hex to decimal
                    currMeasureTime = CalculateMeasureTime(currMeasureLength, currBpm);
                    break;
                case "08": // Extended BPM change
                    // TODO
                    break;
                case "09": // Stop event
                    // TODO
                    break;
                case "11" or "12" or "13" or "14" or "15" or "22" or "23" or "24" or "25": // Regular note
                    List<string> noteObjects = new List<string>();
                    for (int i = 0; i < rest.Length; i += 2)
                    {
                        noteObjects.Add(rest.Substring(i, 2));
                    }

                    for (int noteIndex = 0; noteIndex < noteObjects.Count; noteIndex++)
                    {
                        string noteObj = noteObjects[noteIndex];
                        if (noteObj == "00")
                        {
                            continue; // No note in this position
                        }

                        int quantization = noteObjects.Count;
                        double relativeTime = noteIndex * (currMeasureTime / quantization);

                        notes.Add(new Note
                        {
                            Time = (uint)(relativeTime + currStartingTimestamp),
                            Lane = lane ?? throw new InvalidDataException($"Invalid lane '{channel}' in PMS file '{filePath}'."),
                            KeysoundFile = wavDict.ContainsKey(noteObj) ? wavDict[noteObj] : null
                        });
                    }

                    break;
                case "31" or "32" or "33" or "34" or "35" or "42" or "43" or "44" or "45": // Invisible note
                    // TODO
                    break;
                case "51" or "52" or "53" or "54" or "55" or "62" or "63" or "64" or "65": // Long note start/end
                    // TODO
                    break;
            }
        }

        return notes;
    }

    /// <summary>
    /// Helper method that reads a PMS file and gets key-value pairs of (Id, FilePath)
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    private static Dictionary<string, string> GetWavDict(string filePath)
    {
        Dictionary<string, string> wavDict = new Dictionary<string, string>();

        // Match if:
        // Line starts with "#WAV"
        // Followed by two alphanumeric characters (the key)
        // Followed by the rest of the line after whitespace (the value)
        var regex = new Regex(@"^#WAV(\w{2})\s+(.+)$");
        foreach (string line in File.ReadLines(filePath, Encoding.GetEncoding(932))) // Shift_JIS encoding
        {
            var match = regex.Match(line);
            if (match.Success)
            {
                string key = match.Groups[1].Value;
                string value = match.Groups[2].Value;
                wavDict[key] = value;
            }

            if (string.IsNullOrWhiteSpace(line) && wavDict.Count > 0)
            {
                break; // Early exit after reading all WAV definitions
            }
        }
        return wavDict;
    }

    private static double CalculateMeasureTime(uint measureLength, double bpm)
    {
        // Calculate the time in milliseconds for one beat
        double beatTime = 60000.0 / bpm;
        // Calculate the time for the entire measure
        return beatTime * measureLength;
    }

    private static T Required<T>(T? value, string field, string filePath) where T : struct
    {
        return value ?? throw new InvalidDataException(
            $"Missing required field '{field}' in PMS file '{filePath}'.");
    }

    private static string Required(string? value, string field, string filePath)
    {
        return value ?? throw new InvalidDataException(
            $"Missing required field '{field}' in PMS file '{filePath}'.");
    }

    private static Difficulty? GetDifficultyByFilename(string filePath)
    {
        // Get contents inside square brackets from the file name
        var regex = @"\[(.*?)\]";
        var matches = Regex.Matches(Path.GetFileNameWithoutExtension(filePath), regex);

        foreach (Match match in matches)
        {
            var matchStr = match.Value.ToLowerInvariant();
            if (matchStr.Contains("easy"))
            {
                return Difficulty.Easy;
            }
            if (matchStr.Contains("normal"))
            {
                return Difficulty.Normal;
            }
            if (matchStr.Contains("hyper"))
            {
                return Difficulty.Hyper;
            }
            if (matchStr.Contains("extra") || matchStr.Contains("ex"))
            {
                return Difficulty.Extra;
            }
        }

        return null;
    }
}
