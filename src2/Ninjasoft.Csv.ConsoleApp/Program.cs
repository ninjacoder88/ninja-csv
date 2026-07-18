using Ninjasoft.Csv;
using Ninjasoft.Csv.ConsoleApp;

const string BasePath = "/media/datadrive/git/ninja-csv/src2/Ninjasoft.Csv.ConsoleApp/files";

int.TryParse("", out int value);
Console.WriteLine(value);

foreach(Basic item in CsvReader.Read<Basic>(Path.Combine(BasePath, "basic.csv"), new CsvReaderOptions{RowsToSkip = 1, TreatEmptyAsDefault = true}))
{
    Console.WriteLine(item);
}

Console.WriteLine("----------");

foreach(Basic item in CsvReader.Read<Basic>(Path.Combine(BasePath, "quote.csv"), new CsvReaderOptions{RowsToSkip = 1, ContainsQuotes = true}))
{
    Console.WriteLine(item);
}

Console.WriteLine("----------");

List<Basic> b = CsvReader.Read<Basic>(Path.Combine(BasePath, "quote.csv"), new CsvReaderOptions{RowsToSkip = 1, ContainsQuotes = true}).ToList();
foreach(Basic item in b)
{
    Console.WriteLine(item);
}

Console.WriteLine("----------");

// foreach(Test item in CsvReader.Read<Test>(Path.Combine(BasePath, "basic.csv"), new CsvReaderOptions{RowsToSkip = 1}))
// {
//     Console.Write($"Id: {item.Id} | ");
//     Console.Write($"Name: {item.Name} | ");
//     Console.WriteLine($"Description: {item.Description}");
// }

List<Basic> list = [
    new Basic(){Id = 1, Description = "A", Name = "ABC", Price = 2.0d},
    new Basic(){Id = 2, Description = "B", Name = "DEF", Price = 2.1d},
];
CsvWriter.Write<Basic>(Path.Combine(BasePath, "writeit.csv"), list, new CsvWriterOptions{Overwrite = true});