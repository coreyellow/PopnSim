using Microsoft.Xna.Framework;
using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class PackRow
{
    // Inherits from SongWheelRow

    public Chartpack Chartpack { get; private set; }

    partial void CustomInitialize()
    {
        Visual.Click += HandleSelect;
    }

    public PackRow(Chartpack chartpack) : this()
    {
        Chartpack = chartpack;
        PackNameText.Text = chartpack.Title;
        ChartsetCountText.Text = chartpack.CountChartsets().ToString();
    }

    protected override void ApplySelectionProgress(float progress)
    {
        BackgroundFillRed = (int)MathHelper.Lerp(0f, DarkGrayRed, progress);
        BackgroundFillGreen = (int)MathHelper.Lerp(0f, DarkGrayGreen, progress);
        BackgroundFillBlue = (int)MathHelper.Lerp(0f, DarkGrayBlue, progress);

        Width = MathHelper.Lerp(500f, 600f, progress);
    }
}
