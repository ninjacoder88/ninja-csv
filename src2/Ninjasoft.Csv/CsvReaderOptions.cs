namespace Ninjasoft.Csv;

public record CsvReaderOptions
{
    public int RowsToSkip {get;set;}
    public string Delimiter {get;set;} = ",";
    public bool ContainsQuotes {get;set;}
    public bool TreatQuotedNullAsNull {get;set;}
    public bool TreatEmptyAsDefault {get;set;}
}