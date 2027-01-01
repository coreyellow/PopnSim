using Gum.Wireframe;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Xna.Framework;
using PopnSim;
using PopnSim.Utilities;
using System;
using System.Collections.Generic;

namespace Content.Components.SongSelectScreen;

partial class SongWheel
{
    private ILogger<SongWheel> _logger = null!;
    private IChartService _chartService = null!;
    private readonly List<PackContainer> _containers = new();

    /// <summary>
    /// The index of the container that is currently selected.
    /// -1 indicates that no container is selected.
    /// </summary>
    private int _selectedIndex = -1;

    public event EventHandler? SelectionChanged;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<SongWheel>() ?? NullLogger<SongWheel>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>()
            ?? throw new InvalidOperationException("IChartService not found in service provider.");

        SongWheelContainer.Y = Game1.GraphicsDevice.Viewport.Height / 2f;

        AddPackContainers();
    }

    private void AddPackContainers()
    {
        var chartpacks = _chartService.Songs;
        foreach (var chartpack in chartpacks)
        {
            var container = new PackContainer(chartpack);
            _containers.Add(container);

            container.PackRow.Clicked += (_, _) => SelectContainer(_containers.IndexOf(container));
            container.SelectionChanged += (_, e) => CenterChartRow(e.RowIndex);
            SongWheelContainer.AddChild(container);
        }

        _logger.LogDebug("Added {Count} pack containers to the SongWheelContainer.", _containers.Count);
    }

    private void SelectContainer(int index)
    {
        if (index < 0 || index >= _containers.Count)
        {
            _logger.LogWarning("Attempted to select row at index {Index}, which is out of bounds.", index);
            return;
        }

        var wasLayoutSuspended = GraphicalUiElement.IsAllLayoutSuspended;
        GraphicalUiElement.IsAllLayoutSuspended = true;
        try
        {
            if (_selectedIndex.Equals(index))
            {
                _containers[_selectedIndex].PackRow.DeselectRow();
                _containers[_selectedIndex].Collapse();
                _selectedIndex = -1;
            }
            else
            {
                if (_selectedIndex != -1)
                {
                    _containers[_selectedIndex].PackRow.DeselectRow();
                    _containers[_selectedIndex].Collapse();
                }

                _selectedIndex = index;
                _containers[_selectedIndex].PackRow.SelectRow();
                _containers[_selectedIndex].Expand();
            }
        }
        finally
        {
            GraphicalUiElement.IsAllLayoutSuspended = wasLayoutSuspended;
        }

        SongWheelContainer.UpdateLayout();
        if (_selectedIndex != -1)
        {
            CenterChartRow(chartRowIndex: 0);
        }

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void CenterPackRow(int index)
    {
        if (index < 0 || index >= _containers.Count)
        {
            _logger.LogError("Attempted to center row at index {Index}, which is out of bounds.", index);
            return;
        }

        var parent = Visual.Parent;
        if (parent == null)
        {
            _logger.LogWarning("Cannot center row at index {Index} because SongWheel has no parent.", index);
            return;
        }

        var centeredRow = _containers[index].PackRow;
        var parentCenterY = parent.AbsoluteTop + parent.AbsoluteHeight / 2f;
        var rowCenterY = centeredRow.Visual.AbsoluteTop + centeredRow.Visual.AbsoluteHeight / 2f;

        SongWheelContainer.Y += parentCenterY - rowCenterY;
        SongWheelContainer.UpdateLayout();
        UpdateVisibilities();
    }

    private void CenterChartRow(int chartRowIndex)
    {
        var container = _containers[_selectedIndex];
        if (chartRowIndex < 0 || chartRowIndex >= container.ChartRows.Length)
        {
            _logger.LogError("Attempted to center chart row at index {ChartRowIndex}, which is out of bounds for container {Container}.", chartRowIndex, container.Chartpack.Title);
            return;
        }

        var parent = Visual.Parent;
        if (parent == null)
        {
            _logger.LogWarning("Cannot center chart row at index {ChartRowIndex} because SongWheel has no parent.", chartRowIndex);
            return;
        }

        var centeredRow = container.ChartRows[chartRowIndex];
        var parentCenterY = parent.AbsoluteTop + parent.AbsoluteHeight / 2f;
        var rowCenterY = centeredRow.Visual.AbsoluteTop + centeredRow.Visual.AbsoluteHeight / 2f;

        SongWheelContainer.Y += parentCenterY - rowCenterY;
        SongWheelContainer.UpdateLayout();
        UpdateVisibilities();
    }

    private void UpdateVisibilities()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _containers.Count)
        {
            return;
        }

        var viewportTop = Visual.AbsoluteTop;
        var viewportBottom = Visual.AbsoluteBottom;
        var wasLayoutSuspended = GraphicalUiElement.IsAllLayoutSuspended;
        GraphicalUiElement.IsAllLayoutSuspended = true;
        try
        {
            foreach (var chartRow in _containers[_selectedIndex].ChartRows)
            {
                var isVisible = IntersectsViewport(
                    chartRow.Visual.AbsoluteTop,
                    chartRow.Visual.AbsoluteHeight,
                    viewportTop,
                    viewportBottom);

                chartRow.SetContentsVisible(isVisible);
            }
        }
        finally
        {
            GraphicalUiElement.IsAllLayoutSuspended = wasLayoutSuspended;
            if (!wasLayoutSuspended)
            {
                SongWheelContainer.UpdateLayout();
            }
        }
    }

    private static bool IntersectsViewport(float top, float height, float viewportTop, float viewportBottom)
    {
        var bottom = top + height;
        return bottom >= viewportTop && top <= viewportBottom;
    }

    /// <summary>
    /// For use in Update loop.
    /// </summary>
    /// <param name="gameTime"></param>
    public void UpdateAnimations(GameTime gameTime)
    {
        foreach (var container in _containers)
        {
            container.UpdatePackRowAnimation(gameTime);
        }

        // Early exit so that only the selected container's chart rows' animations are updated.
        if (_selectedIndex < 0 || _selectedIndex >= _containers.Count)
            return;

        _containers[_selectedIndex].UpdateChartRowsAnimations(gameTime);
    }
}
