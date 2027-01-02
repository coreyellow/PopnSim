using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class ChartInfo
{
    partial void CustomInitialize()
    {

    }

    public void InitializeFrom(SongWheel songWheel)
    {
        foreach (var container in songWheel.Containers)
        {
            foreach (var chartRow in container.ChartRows)
            {
                chartRow.Selected += (_, _) => UpdateChartInfo(chartRow.Chartset);
            }
        }
    }

    private void UpdateChartInfo(Chartset chartset)
    {
        SongTitleLabelText = chartset.Metadata.Title;
        ArtistLabelText = chartset.Metadata.Artist;
        GenreLabelText = $"Genre: {chartset.Metadata.Genre ?? "Unknown"}";
        BpmLabelText = $"BPM: {chartset.Metadata.InitialBpm:0.##}";
    }
}
