using Gum.GueDeriving;
using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class ChartRow
{
    public Chartset Chartset { get; private set; }
    partial void CustomInitialize()
    {

    }

    public ChartRow(Chartset chartset) : this()
    {
        Chartset = chartset;
        var songTitleText = TextContainer.GetGraphicalUiElementByName("SongTitleText") as TextRuntime;
        songTitleText?.Text = chartset.Metadata.Title;

        var artistText = TextContainer.GetGraphicalUiElementByName("ArtistText") as TextRuntime;
        artistText?.Text = chartset.Metadata.Artist;
    }

    public void SetContentsVisible(bool isVisible)
    {
        // Keep the row itself visible so it continues to occupy space in the stack.
        if (Background.Visible != isVisible)
        {
            Background.Visible = isVisible;
        }

        if (TextContainer.Visible != isVisible)
        {
            TextContainer.Visible = isVisible;
        }
    }
}
