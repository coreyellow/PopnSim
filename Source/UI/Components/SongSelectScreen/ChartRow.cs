using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class ChartRow
{
    // Inherits from SongWheelRow

    public Chartset Chartset { get; private set; }

    partial void CustomInitialize()
    {
        CategoryState = Category.Unselected;
        Visual.ClickBubbling += HandleClick;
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

    protected override void ResetSelectionState()
    {
        CategoryState = Category.Unselected;
    }
}
