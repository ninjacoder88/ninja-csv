using BenchmarkDotNet.Attributes;
using NinjaCsv;
using Ninjasoft.Csv;

namespace CsvBenchmarks;

[MemoryDiagnoser]
public class NinjaCsvVsNinjasoftCsv
{
    [Benchmark]
    public List<Basic> Read() => CsvReader.Read<Basic>("/media/datadrive/git/ninja-csv/benchmarks/files/basic.csv", new CsvReaderOptions{RowsToSkip = 1}).ToList();

    [Benchmark]
    public List<Basic> Parse() => _parser.Parse<Basic>("/media/datadrive/git/ninja-csv/benchmarks/files/basic.csv", t => t.ContainsHeaderRow = true).ToList();

    private readonly CsvParser _parser = new();
}

public class Basic
{
    [Column(0)]
    public int Id {get;set;}

    [Column(1)]
    public string Name {get;set;}

    [Column(2)]
    public string Description {get;set;}

    [Column(3)]
    public double Value {get;set;}

    [Column(4)]
    public bool Active {get;set;}
}