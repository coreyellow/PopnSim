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
    private readonly List<PackRow> _rows = new();
    private int _selectedIndex = -1;
    public event EventHandler? SelectionChanged;

    partial void CustomInitialize()
    {
        var loggerFactory = Game1.Instance.Services.GetService<ILoggerFactory>();
        _logger = loggerFactory?.CreateLogger<SongWheel>() ?? NullLogger<SongWheel>.Instance;

        _chartService = Game1.Instance.Services.GetService<IChartService>()
            ?? throw new InvalidOperationException("IChartService not found in service provider.");

        AddPackRows();
    }

    private void AddPackRows()
    {
        var chartpacks = _chartService.Songs;
        foreach (var chartpack in chartpacks)
        {
            var row = new PackRow(chartpack);
            _rows.Add(row);

            row.Clicked += (_, _) => SelectRow(_rows.IndexOf(row));
            AddChild(row);
        }
    }

    private void SelectRow(int index)
    {
        if (index < 0 || index >= _rows.Count)
        {
            _logger.LogWarning("Attempted to select row at index {Index}, which is out of bounds.", index);
            return;
        }

        _selectedIndex = index;

        foreach (var row in _rows)
        {
            row.IsSelected = false;
        }
        _rows[index].IsSelected = true;

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
}
