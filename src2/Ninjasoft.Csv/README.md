# Ninjasoft.Csv

## Reading

Example data class. Note the columns are zero based.
```
using Ninjasoft.Csv;

public class Item
{
    [Column(2)]
    public string Description {get;set;}
    [Column(0)]
    public int Id {get;set;}
    [Column(1)]
    public string Name {get;set;}    
}
```

### Example 1
```
string filePath = "/data/items.csv";
foreach(Item item in CsvReader.Read<Item>(filePath))
{
    //... do stuff
}
```

### Example 2
```
string filePath = "/data/items.csv";
CsvReaderOptions options = new() {RowsToSkip = 1};
foreach(Item item in CsvReader.Read<Item>(filePath, options))
{
    //... do stuff
}
```

### Options
RowsToSkip - Default is 0; How many rows should be skipped at the beginning. You may want to do this if you have a header row
Delimiter - Default is ",". Currently there is only support for a single charater. We hope to support strings in future versions
ContainsQuotes - Default is false. Enable this if your file uses quotes to denote strings. ie. 1,"Something","Another thing"
TreatQuotedNullAsNull - Default is false. Enable this if your file has the string null and you want to treat it as a null value when parsing.

## Writing
Not supported in this version