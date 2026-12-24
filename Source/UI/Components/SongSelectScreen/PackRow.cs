using PopnSim.Charting;
using System;

namespace Content.Components.SongSelectScreen;

partial class PackRow
{
    public Chartpack Chartpack { get; private set; }
    public event EventHandler? Clicked;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            _isSelected = value;
            CategoryState = value ? Category.Selected : Category.Unselected;
        }
    }

    private bool _isSelected;

    partial void CustomInitialize()
    {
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

    private void AnimateSelected()
    {

    }
}
