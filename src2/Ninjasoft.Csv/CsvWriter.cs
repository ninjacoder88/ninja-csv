using System.Reflection;
using Ninjasoft.Csv.Internal;

namespace Ninjasoft.Csv;

public static class CsvWriter
{
    public static void Write<T>(string filePath, IEnumerable<T> source, CsvWriterOptions? options = null) where T : class
    {
        if(string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("filePath must have a value");

        if(options == null)
            options = new CsvWriterOptions();

        if(File.Exists(filePath) && !options.Overwrite)
            throw new Exception("File already exists. Either delete the file or update the options to overwrite the file");

        Dictionary<int, PropertyDetail> propertyDetailLookup = BuildPropertyLookup<T>();

        using StreamWriter writer = new(filePath);
        foreach(T item in source)
        {
            //dont write trailing comma
            for(int i = 0; i < propertyDetailLookup.Keys.Max(); i++)
            {
                if(!propertyDetailLookup.TryGetValue(i, out PropertyDetail? pd))
                {
                    writer.Write(options.Delimiter);
                    continue;
                }
   
                PropertyInfo? pi = item.GetType().GetProperty(pd.Name);
                if(pi == null)
                    continue;
                MethodInfo? getMethod = pi.GetGetMethod();
                if(getMethod == null)
                    continue;
                object? obj = getMethod.Invoke(item, null);
                if(obj != null)
                    writer.Write(obj);
                writer.Write(options.Delimiter);
            }

            writer.WriteLine();
        }

        //throw new NotImplementedException("this method will be implemented in version 3.1");
    }

    private record PropertySomething(bool IsNumber, bool IsNullable);

    private static Dictionary<int, PropertyDetail> BuildPropertyLookup<T>()
    {
        Dictionary<int, PropertyDetail> dictionary = [];
        foreach(PropertyInfo propertyInfo in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Column? column = propertyInfo.GetCustomAttribute<Column>();
            if(column == null)
                continue;

            if(column.Position < 0)
                continue;

            MethodInfo? setMethod = propertyInfo.GetSetMethod() ?? throw new Exception($"there is not public set method for {propertyInfo.Name}. either make a public setter or remove the property");

            dictionary[column.Position] = new PropertyDetail(column.Position, setMethod, propertyInfo.PropertyType, null, false, false, propertyInfo.Name);
        }
        return dictionary;
    }
}
