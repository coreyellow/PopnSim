using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class PackContainer
{
    public Chartpack Chartpack { get; private set; }
    public PackRow PackRow { get; private set; }
    partial void CustomInitialize()
    {

    }

    public PackContainer(Chartpack chartpack) : this()
    {
        Chartpack = chartpack;
        PackRow = new PackRow(chartpack);
        AddChild(PackRow);
    }
}
