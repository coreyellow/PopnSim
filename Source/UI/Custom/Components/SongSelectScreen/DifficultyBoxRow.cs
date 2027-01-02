using PopnSim.Charting;

namespace Content.Components.SongSelectScreen;

partial class DifficultyBoxRow
{
    partial void CustomInitialize()
    {

    }

    public void InitializeFrom(SongWheel songWheel)
    {
        foreach (var container in songWheel.Containers)
        {
            foreach (var chartRow in container.ChartRows)
            {
                chartRow.Selected += (_, _) => UpdateChartInfo(chartRow.Chartset);
            }
        }
    }

    private void UpdateChartInfo(Chartset chartset)
    {
        var difficultyLevels = chartset.GetDifficultyLevels();

        EasyBoxLevelLabelText = difficultyLevels.TryGetValue(Difficulty.Easy, out var easyLevel)
            ? easyLevel.ToString() : "-";
        NormalBoxLevelLabelText = difficultyLevels.TryGetValue(Difficulty.Normal, out var normalLevel)
            ? normalLevel.ToString() : "-";
        HyperBoxLevelLabelText = difficultyLevels.TryGetValue(Difficulty.Hyper, out var hyperLevel)
            ? hyperLevel.ToString() : "-";
        ExtraBoxLevelLabelText = difficultyLevels.TryGetValue(Difficulty.Extra, out var extraLevel)
            ? extraLevel.ToString() : "-";
        CustomBoxLevelLabelText = difficultyLevels.TryGetValue(Difficulty.Custom, out var customLevel)
            ? customLevel.ToString() : "-";
    }
}
