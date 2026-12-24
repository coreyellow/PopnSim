using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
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
    /// The index of the container that is currently selected 
    /// </summary>
    private int _selectedIndex = -1;

    public event EventHandler? SelectionChanged;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<SongWheel>() ?? NullLogger<SongWheel>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>()
            ?? throw new InvalidOperationException("IChartService not found in service provider.");

        AddPackContainers();
    }

    private void AddPackContainers()
    {
        var chartpacks = _chartService.Songs;
        foreach (var chartpack in chartpacks)
        {
            var container = new PackContainer(chartpack);
            _containers.Add(container);

            container.PackRow.Clicked += (_, _) => SelectRow(_containers.IndexOf(container));
            AddChild(container);
        }

        _logger.LogDebug("Added {Count} pack containers to the SongWheel.", _containers.Count);
    }

    private void SelectRow(int index)
    {
        if (index < 0 || index >= _containers.Count)
        {
            _logger.LogWarning("Attempted to select row at index {Index}, which is out of bounds.", index);
            return;
        }

        _selectedIndex = index;

        for (int i = 0; i < _containers.Count; i++)
        {
            _containers[i].PackRow.IsSelected = (i == index);
        }

        CenterRow(index);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void CenterRow(int index)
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

        var centeredRow = _containers[index];
        var parentCenterY = parent.AbsoluteTop + parent.AbsoluteHeight / 2f;
        var rowCenterY = centeredRow.Visual.AbsoluteTop + centeredRow.Visual.AbsoluteHeight / 2f;

        Visual.Y += parentCenterY - rowCenterY;
    }
}
