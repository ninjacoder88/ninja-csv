namespace Ninjasoft.Csv;

public record CsvWriterOptions
{
    public bool Overwrite { get; set; } = true;
    public string Delimiter { get; set; } = ",";
}