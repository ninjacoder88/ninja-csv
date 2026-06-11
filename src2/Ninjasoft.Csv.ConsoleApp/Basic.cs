using Ninjasoft.Csv;

namespace Ninjasoft.Csv.ConsoleApp;

public class Basic
{
    [Column(0)]
    public int Id {get;set;}

    [Column(1)]
    public string Name {get;set;}

    [Column(2)]
    public string Description {get;set;}
}