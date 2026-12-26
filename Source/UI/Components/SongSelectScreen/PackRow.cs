using Gum.Wireframe;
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
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            Visual.PlayAnimation(value ? "Select" : "Unselect");
            //CategoryState = value ? Category.Selected : Category.Unselected;
        }
    }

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
}
