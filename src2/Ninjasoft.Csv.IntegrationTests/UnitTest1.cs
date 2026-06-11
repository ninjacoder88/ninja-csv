using Ninjasoft.Csv;

namespace Ninjasoft.Csv.IntegrationTests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        foreach(Basic item in CsvReader.Read<Basic>("/media/datadrive/git/ninja-csv/src2/Ninjasoft.Csv.IntegrationTests/files/basic.csv"))
        {
            //Console.WriteLine($"{item.Id}");
            Assert.That(item.Id, Is.EqualTo(2));
        }
        //Assert.Fail();
    }
}

public class Basic
{
    [Column(0)]
    public int Id {get;set;}

    [Column(1)]
    public string Name {get;set;}

    [Column(2)]
    public string Description {get;set;}
}