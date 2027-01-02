using Microsoft.Xna.Framework;
using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class ChartRow
{
    // Inherits from SongWheelRow

    public Chartset Chartset { get; private set; }

    partial void CustomInitialize()
    {
        Visual.ClickBubbling += HandleSelect;
    }

    public ChartRow(Chartset chartset) : this()
    {
        Chartset = chartset;
        SongTitleLabelText = chartset.Metadata.Title;
        ArtistLabelText = chartset.Metadata.Artist;
    }

    /// <summary>
    /// Used instead of making ChartRow invisible so it continues to occupy space in the stack.
    /// </summary>
    /// <param name="isVisible"></param>
    public void SetContentsVisible(bool isVisible)
    {
        if (Background.Visible != isVisible)
        {
            Background.Visible = isVisible;
        }

        if (TextContainer.Visible != isVisible)
        {
            TextContainer.Visible = isVisible;
        }
    }

    protected override void ApplySelectionProgress(float progress)
    {
        BackgroundFillRed = (int)MathHelper.Lerp(0f, DarkGrayRed, progress);
        BackgroundFillGreen = (int)MathHelper.Lerp(0f, DarkGrayGreen, progress);
        BackgroundFillBlue = (int)MathHelper.Lerp(0f, DarkGrayBlue, progress);

        X = MathHelper.Lerp(100f, 20f, progress);
    }
}
