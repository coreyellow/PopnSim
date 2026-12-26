using PopnSim.Charting;
using System;

namespace Content.Components.SongSelectScreen;

partial class PackContainer
{
    public Chartpack Chartpack { get; private set; }
    public PackRow PackRow { get; private set; }
    public ChartRow[] ChartRows { get; private set; }
    public bool IsExpanded { get; private set; } = false;

    /// <summary>
    /// The index of the chart row that is currently selected.
    /// -1 indicates that no chart row is selected.
    /// </summary>
    public int _selectedIndex = -1;
    public EventHandler? SelectionChanged;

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
            var chartRowIndex = i;
            chartRow.Clicked += (_, _) => SelectChartRow(chartRowIndex);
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

    private void SetExpanded(bool expand)
    {
        IsExpanded = expand;
        if (!expand && _selectedIndex != -1)
        {
            ChartRows[_selectedIndex].ResetSelection();
            _selectedIndex = -1;
        }

        foreach (var chartRow in ChartRows)
        {
            if (expand)
            {
                AddChild(chartRow);
            }
            else
            {
                RemoveChild(chartRow);
            }
        }
    }

    private void SelectChartRow(int index)
    {
        if (index < 0 || index >= ChartRows.Length)
        {
            return;
        }
        if (_selectedIndex.Equals(index))
        {
            ChartRows[_selectedIndex].IsSelected = false;
            _selectedIndex = -1;
        }
        else
        {
            if (_selectedIndex != -1)
            {
                ChartRows[_selectedIndex].IsSelected = false;
            }
            ChartRows[index].IsSelected = true;
            _selectedIndex = index;
        }
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
}
