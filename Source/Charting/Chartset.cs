using System.Collections.Generic;

namespace PopnSim.Charting;

public class Chartset
{
    public string DirName { get; init; }
    public ChartsetMetadata Metadata { get; init; }
    public Chart[] Charts { get; init; }

    public Chartset(string dirName, ChartsetMetadata metadata, Chart[] charts)
    {
        DirName = dirName;
        Metadata = metadata;
        Charts = charts;
    }

    public override string ToString()
    {
        return $"Chartset: {Metadata.Artist} - {Metadata.Title}, " +
            $"Genre: {Metadata.Genre}, " +
            $"InitialBpm: {Metadata.InitialBpm}, Charts: {Charts.Length}";
    }

    public Dictionary<Difficulty, uint> GetDifficultyLevels()
    {
        Dictionary<Difficulty, uint> difficultyDict = new();

        foreach (var chart in Charts)
        {
            difficultyDict[chart.Metadata.Difficulty] = chart.Metadata.Level ?? 0;
        }

        return difficultyDict;
    }
}
