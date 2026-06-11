using Ninjasoft.Csv;
using Ninjasoft.Csv.ConsoleApp;

const string BasePath = "/media/datadrive/git/ninja-csv/src2/Ninjasoft.Csv.ConsoleApp/files";

foreach(Basic item in CsvReader.Read<Basic>(Path.Combine(BasePath, "basic.csv"), new CsvReaderOptions{RowsToSkip = 1}))
{
    Console.Write($"Id: {item.Id} | ");
    Console.Write($"Name: {item.Name} | ");
    Console.WriteLine($"Description: {item.Description}");
}

Console.WriteLine("----------");

foreach(Basic item in CsvReader.Read<Basic>(Path.Combine(BasePath, "quote.csv"), new CsvReaderOptions{RowsToSkip = 1, ContainsQuotes = true}))
{
    Console.Write($"Id: {item.Id} | ");
    Console.Write($"Name: {item.Name} | ");
    Console.WriteLine($"Description: {item.Description}");
}

Console.WriteLine("----------");

List<Basic> b = CsvReader.Read<Basic>(Path.Combine(BasePath, "quote.csv"), new CsvReaderOptions{RowsToSkip = 1, ContainsQuotes = true}).ToList();
foreach(Basic item in b)
{
    Console.Write($"Id: {item.Id} | ");
    Console.Write($"Name: {item.Name} | ");
    Console.WriteLine($"Description: {item.Description}");
}

Console.WriteLine("----------");

// foreach(Test item in CsvReader.Read<Test>(Path.Combine(BasePath, "basic.csv"), new CsvReaderOptions{RowsToSkip = 1}))
// {
//     Console.Write($"Id: {item.Id} | ");
//     Console.Write($"Name: {item.Name} | ");
//     Console.WriteLine($"Description: {item.Description}");
// }