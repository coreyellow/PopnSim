using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class PackRow
{
    partial void CustomInitialize()
    {

    }

    public PackRow(Chartpack chartpack) : this()
    {
        PackNameText.Text = chartpack.Title;
        ChartsetCountText.Text = chartpack.CountChartsets().ToString();
    }
}
