using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PopnSim;
using PopnSim.Utilities;
using System;

namespace Content.Components.SongSelectScreen;

partial class SongWheel
{
    private ILogger<SongWheel> _logger = null!;
    private IChartService _chartService = null!;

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
            var packRow = new PackRow(chartpack);
            this.AddChild(packRow);
        }
    }
}
