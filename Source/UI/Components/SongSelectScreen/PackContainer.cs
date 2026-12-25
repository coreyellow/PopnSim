using Gum.Wireframe;
using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class PackContainer
{
    public Chartpack Chartpack { get; private set; }
    public PackRow PackRow { get; private set; }
    public ChartRow[] ChartRows { get; private set; }

    partial void CustomInitialize()
    {

    }

    public PackContainer(Chartpack chartpack) : this()
    {
        Chartpack = chartpack;
        PackRow = new PackRow(chartpack);
        AddChild(PackRow);

        var chartsets = chartpack.Chartsets;
        ChartRows = new ChartRow[chartsets.Count];
        for (int i = 0; i < chartsets.Count; i++)
        {
            var chartRow = new ChartRow(chartsets[i]);
            ChartRows[i] = chartRow;
        }
    }

    public void Expand()
    {
        SetExpanded(true);
    }

    public void Collapse()
    {
        SetExpanded(false);
    }

    private void SetExpanded(bool isExpanded)
    {
        var wasLayoutSuspended = GraphicalUiElement.IsAllLayoutSuspended;
        GraphicalUiElement.IsAllLayoutSuspended = true;
        try
        {
            foreach (var chartRow in ChartRows)
            {
                if (isExpanded)
                {
                    AddChild(chartRow);
                }
                else
                {
                    RemoveChild(chartRow);
                }
            }
        }
        finally
        {
            GraphicalUiElement.IsAllLayoutSuspended = wasLayoutSuspended;
            if (!wasLayoutSuspended)
            {
                Visual.Parent?.UpdateLayout();
            }
        }
    }
}
