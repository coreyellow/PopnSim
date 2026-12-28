using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class PackRow
{
    // Inherits from SongWheelRow

    public Chartpack Chartpack { get; private set; }

    partial void CustomInitialize()
    {
        CategoryState = Category.Unselected;
        Visual.Click += HandleClick;
    }

    public PackRow(Chartpack chartpack) : this()
    {
        Chartpack = chartpack;
        PackNameText.Text = chartpack.Title;
        ChartsetCountText.Text = chartpack.CountChartsets().ToString();
    }

    protected override void ResetSelectionState()
    {
        CategoryState = Category.Unselected;
    }
}
