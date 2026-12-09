using PopnSim.Charting;
using PopnSim.Utilities;
using System;
using System.Text;

namespace TestConsole;

internal class Program
{
    static void Main(string[] args)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Console.OutputEncoding = System.Text.Encoding.GetEncoding(932);

        Console.WriteLine(Directory.GetCurrentDirectory());
        var songs = ChartLoader.LoadCharts("../../../../Songs");
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(true);
    }
}

