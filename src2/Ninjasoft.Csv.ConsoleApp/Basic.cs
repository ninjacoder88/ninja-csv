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

    [Column(3)]
    public double? Price {get;set;}

    [Column(4)]
    public DateTime IntroDate {get;set;}

    [Column(5)]
    public DateTime? OutroDate {get;set;}

    [Column(6)]
    public int Quantity {get;set;}

    public override string ToString()
    {
        return $"Id: {Id} | Name: {Name} | Description: {Description} | Price: {Price} | Intro: {IntroDate:yyyy-MM-dd} | Outro: {OutroDate?.ToString("yyyy-MM-dd")} | Qty: {Quantity} ";
    }
}