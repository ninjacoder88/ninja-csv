using BenchmarkDotNet.Attributes;
using NinjaCsv;

namespace Ninjasoft.Csv.ConsoleApp;

public class NinjaCsvVsNinjasoftCsv
{

    [Benchmark]
    public List<Basic> Parse() => _parser.Parse<Basic>("/media/datadrive/git/ninja-csv/src2/Ninjasoft.Csv.ConsoleApp/files/basic.csv").ToList();

    [Benchmark]
    public List<Basic> Read() => CsvReader.Read<Basic>("/media/datadrive/git/ninja-csv/src2/Ninjasoft.Csv.ConsoleApp/files/basic.csv").ToList();

    private readonly CsvParser _parser = new();
}