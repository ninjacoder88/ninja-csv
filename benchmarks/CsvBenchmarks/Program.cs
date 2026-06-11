// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using CsvBenchmarks;
using Ninjasoft.Csv;

BenchmarkRunner.Run<NinjaCsvVsNinjasoftCsv>();

//CsvReader.Read<Basic>("/media/datadrive/git/ninja-csv/benchmarks/files/basic.csv", new CsvReaderOptions{RowsToSkip = 1}).ToList();
