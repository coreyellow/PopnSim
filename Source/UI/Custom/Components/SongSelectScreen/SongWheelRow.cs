using Microsoft.Xna.Framework;
using System;

namespace Content.Components.SongSelectScreen;

/// <summary>
/// Treat as abstract.
/// </summary>
partial class SongWheelRow
{
    private const float SelectionDuration = 0.15f;
    private const int AnimationFps = 120;

    protected const float DarkGrayRed = 70f;
    protected const float DarkGrayGreen = 70f;
    protected const float DarkGrayBlue = 80f;

    /// <summary>
    /// The current progress of the selection animation, 
    /// ranging from 0 (unselected) to 1 (fully selected).
    /// </summary>
    private float _selectionProgress = 0f;

    /// <summary>
    /// The beginning keyframe of the animation.
    /// </summary>
    private float _animationStart = 0f;

    /// <summary>
    /// The target keyframe of the animation.
    /// </summary>
    private float _animationTarget = 0f;

    /// <summary>
    /// The elapsed time of the animation.
    /// </summary>
    private float _animationTime = 0f;

    /// <summary>
    /// Used to store the accumulated ElapsedGameTime between update calls.
    /// Resets when the next animation frame occurs.
    /// </summary>
    private float _accumulatedTime = 0f;

    public event EventHandler? Selected;
    public bool IsSelected { get; private set; }

    protected void HandleSelect(object sender, EventArgs e)
    {
        Selected?.Invoke(this, EventArgs.Empty);
    }

    public void SelectRow()
    {
        IsSelected = true;
        BeginSelectionAnimation(target: 1f);
    }

    public void DeselectRow()
    {
        IsSelected = false;
        BeginSelectionAnimation(target: 0f);
    }

    public void ResetSelection()
    {
        IsSelected = false;
        _selectionProgress = 0f;
        _animationStart = 0f;
        _animationTarget = 0f;
        _animationTime = 0f;

        ApplySelectionProgress(0f);
    }

    /// <summary>
    /// For use in Update loop.
    /// </summary>
    /// <param name="gameTime"></param>
    public void UpdateAnimation(GameTime gameTime)
    {
        if (_selectionProgress == _animationTarget)
        {
            return;
        }

        _accumulatedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_accumulatedTime > 1f / AnimationFps)
        {
            _animationTime += _accumulatedTime;
            _accumulatedTime = 0f;
        }
        else
        {
            return;
        }

        var linearProgress = MathHelper.Clamp(
            _animationTime / SelectionDuration, 0f, 1f);

        var easedProgress = linearProgress * linearProgress *
                            (3f - 2f * linearProgress);

        _selectionProgress = MathHelper.Lerp(
            _animationStart,
            _animationTarget,
            easedProgress);

        ApplySelectionProgress(_selectionProgress);

        if (linearProgress >= 1f)
        {
            _selectionProgress = _animationTarget;
            ApplySelectionProgress(_selectionProgress);
        }
    }

    private void BeginSelectionAnimation(float target)
    {
        _animationStart = _selectionProgress;
        _animationTarget = target;
        _animationTime = 0f;
    }

    /// <summary>
    /// Takes the progress and applies it to the row's visual properties.
    /// Implement this in derived classes.
    /// </summary>
    /// <param name="progress"></param>
    protected virtual void ApplySelectionProgress(float progress)
    {
    }
}
