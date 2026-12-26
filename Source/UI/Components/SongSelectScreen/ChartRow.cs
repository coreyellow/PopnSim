using Gum.GueDeriving;
using Gum.Wireframe;
using PopnSim.Charting;
using System;

namespace Content.Components.SongSelectScreen;

partial class ChartRow
{
    public Chartset Chartset { get; private set; }
    public event EventHandler? Clicked;
    public bool IsSelected => _isSelected;

    private bool _isSelected;

    partial void CustomInitialize()
    {
        CategoryState = Category.Unselected;
        Visual.ClickBubbling += HandleClick;
    }

    public ChartRow(Chartset chartset) : this()
    {
        Chartset = chartset;
        var songTitleText = TextContainer.GetGraphicalUiElementByName("SongTitleText") as TextRuntime;
        songTitleText?.Text = chartset.Metadata.Title;

        var artistText = TextContainer.GetGraphicalUiElementByName("ArtistText") as TextRuntime;
        artistText?.Text = chartset.Metadata.Artist;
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

    private void HandleClick(object? sender, EventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}
