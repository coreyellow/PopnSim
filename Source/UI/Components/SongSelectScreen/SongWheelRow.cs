using Gum.Wireframe;
using System;

namespace Content.Components.SongSelectScreen;

/// <summary>
/// Treat as abstract.
/// </summary>
partial class SongWheelRow
{
    public event EventHandler? Clicked;
    public bool IsSelected { get; private set; }

    protected void HandleClick(object? sender, EventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }

    public void SelectRow()
    {
        if (IsSelected)
        {
            return;
        }

        IsSelected = true;
        Visual.PlayAnimation("Select");
    }

    public void DeselectRow()
    {
        if (!IsSelected)
        {
            return;
        }

        IsSelected = false;
        Visual.PlayAnimation("Unselect");
    }

    public void ResetSelection()
    {
        IsSelected = false;
        ResetSelectionState();
    }

    protected virtual void ResetSelectionState()
    {
    }
}
