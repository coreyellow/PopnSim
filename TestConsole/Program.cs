using PopnSim.Charting;
using PopnSim.Utilities;
using System.Text;

namespace TestConsole;

internal class Program
{
    static void Main(string[] args)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Console.OutputEncoding = System.Text.Encoding.GetEncoding(932);

        Console.WriteLine(Directory.GetCurrentDirectory());
        ChartService chartService = new ChartService();
        chartService.LoadChartsAsync("../../../../Songs").Wait();

        // Test loading a specific chart
        Chartset testSet = chartService.Songs[0].Chartsets[0];
        Chart testChart = testSet.Charts[0];
        chartService.LoadChartNotes(testSet, ref testChart);

        List<Note> testNotes = testChart.Notes.OrderBy(n => n.Time).ToList();
        for (int i = testNotes.Count - 1; i >= 0; i--)
        {
            Note note = testNotes[i];
            string noteVisual = "---------";
            char[] noteVisualChars = noteVisual.ToCharArray();
            noteVisualChars[(int)(note.Lane - 1)] = '0';
            Console.WriteLine($"{i} - Time: {note.Time}, Lane: {new string(noteVisualChars)}, Keysound: {note.KeysoundFile}");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(true);
    }
}

