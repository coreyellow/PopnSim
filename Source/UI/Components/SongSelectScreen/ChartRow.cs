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
}
