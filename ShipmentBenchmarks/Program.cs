using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<ShipmentListBenchmarks>();

[MemoryDiagnoser]
public class ShipmentListBenchmarks
{
    private const string Line = "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)]
    public int LineCount;

    // Way A: a normal string (the baseline)
    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string text = "";
        for (int i = 0; i < LineCount; i++)
        {
            text += Line + "\n";
        }
        return text;
    }

    // Way B: a StringBuilder that grows by itself
    [Benchmark]
    public string Builder()
    {
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < LineCount; i++)
        {
            builder.Append(Line).Append('\n');
        }
        return builder.ToString();
    }

    // Way C: a StringBuilder that gets its full size at the start
    [Benchmark]
    public string BuilderWithCapacity()
    {
        StringBuilder builder = new StringBuilder((Line.Length + 1) * LineCount);
        for (int i = 0; i < LineCount; i++)
        {
            builder.Append(Line).Append('\n');
        }
        return builder.ToString();
    }
}