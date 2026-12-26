using Gum.Wireframe;
using PopnSim.Charting;
using System;

namespace Content.Components.SongSelectScreen;

partial class PackRow
{
    public Chartpack Chartpack { get; private set; }
    public event EventHandler? Clicked;
    public bool IsSelected => _isSelected;

    private bool _isSelected;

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

    private void HandleClick(object? sender, EventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }

    public void SelectRow()
    {
        if (_isSelected)
        {
            return;
        }

        _isSelected = true;
        Visual.PlayAnimation("Select");
    }

    public void DeselectRow()
    {
        if (!_isSelected)
        {
            return;
        }

        _isSelected = false;
        Visual.PlayAnimation("Unselect");
    }

    public void ResetSelection()
    {
        _isSelected = false;
        CategoryState = Category.Unselected;
    }
}
