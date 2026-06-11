namespace Ninjasoft.Csv.ConsoleApp;

public class Test
{
    [Column(0)]
    public int Id {get;set;}

    [Column(1)]
    public string Name {get;set;}

    [Column(2)]
    public string Description {get;}
}