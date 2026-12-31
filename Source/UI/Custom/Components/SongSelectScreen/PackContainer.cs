using Microsoft.Xna.Framework;
using PopnSim.Charting;
using System;

namespace Content.Components.SongSelectScreen;

internal class SelectRowEventArgs : EventArgs
{
    public int RowIndex { get; }

    public SelectRowEventArgs(int rowIndex)
    {
        RowIndex = rowIndex;
    }
}

partial class PackContainer
{
    public Chartpack Chartpack { get; private set; }
    public PackRow PackRow { get; private set; }
    public ChartRow[] ChartRows { get; private set; }
    public bool IsExpanded { get; private set; } = false;
    public event EventHandler<SelectRowEventArgs>? SelectionChanged;

    /// <summary>
    /// The index of the chart row that is currently selected.
    /// -1 indicates that no chart row is selected.
    /// </summary>
    public int SelectedIndex { get; private set; } = -1;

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
        if (!expand && SelectedIndex != -1)
        {
            ChartRows[SelectedIndex].ResetSelection();
            SelectedIndex = -1;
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
        if (SelectedIndex.Equals(index))
        {
            ChartRows[SelectedIndex].DeselectRow();
            SelectedIndex = -1;
        }
        else
        {
            if (SelectedIndex != -1)
            {
                ChartRows[SelectedIndex].DeselectRow();
            }
            ChartRows[index].SelectRow();
            SelectedIndex = index;
        }
        SelectionChanged?.Invoke(this, new SelectRowEventArgs(index));
    }

    /// <summary>
    /// For use in Update loop.
    /// </summary>
    /// <param name="gameTime"></param>
    public void UpdateChartRowsAnimations(GameTime gameTime)
    {
        foreach (var chartRow in ChartRows)
        {
            chartRow.UpdateAnimation(gameTime);
        }
    }

    /// <summary>
    /// For use in Update loop.
    /// </summary>
    /// <param name="gameTime"></param>
    public void UpdatePackRowAnimation(GameTime gameTime)
    {
        PackRow.UpdateAnimation(gameTime);
    }
}
