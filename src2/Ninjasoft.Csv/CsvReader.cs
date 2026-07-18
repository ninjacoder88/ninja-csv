using System.Reflection;
using Ninjasoft.Csv.Internal;

namespace Ninjasoft.Csv;

public static class CsvReader
{
    public static IEnumerable<T> Read<T>(string filePath, CsvReaderOptions? options = null) where T : class
    {
        if(string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("filePath must have a value");

        if(!File.Exists(filePath))
            throw new FileNotFoundException($"The file path {filePath} does not exist");

        //options
        if(options == null)
            options = new CsvReaderOptions();

        Dictionary<int, PropertyDetail> propertyDetailLookup = BuildPropertyLookup<T>();

        int lineNumber = 1;
        using StreamReader reader = new(filePath);
        while (reader.Peek() >= 0)
        {
            string? line = reader.ReadLine();

            if (lineNumber <= options.RowsToSkip)
            {
                lineNumber++;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                lineNumber++;
                continue;
            }

            string[] splitLine;
            if (!options.ContainsQuotes)
                splitLine = line.Split(options.Delimiter, StringSplitOptions.None);
            else
                splitLine = line.SplitConsideringQuotes(options.Delimiter[0]);//TODO allow string delimiter

            T instance = Activator.CreateInstance<T>() ?? throw new Exception();

            for (int i = 0; i < splitLine.Length; i++)
            {
                if(!propertyDetailLookup.TryGetValue(i, out PropertyDetail? propertyDetail))
                    continue;

                string cell = splitLine[i];

                object? value = null;

                switch(cell)
                {
                    case "":
                        {
                            if(options.TreatEmptyAsDefault)
                            {
                                if(propertyDetail.IsNullable)
                                    value = null;
                                else
                                    value = GetCellValue(propertyDetail, cell);
                            }
                        }
                        break;
                    default:
                        value = GetCellValue(propertyDetail, cell);
                        break;
                }

                propertyDetail.SetMethod.Invoke(instance, [value]);
            }

            lineNumber++;

            yield return instance;
        }
    }


    private static object? GetCellValue(PropertyDetail propertyDetail, string cell)
    {
        if(propertyDetail.TryParseMethod == null)
            return cell; // try parse method is only null for strings because we dont need to parse a string
        
        bool parsed = propertyDetail.TryParseMethod.InvokeTryParseMethod(cell, out object? value);
        if(!parsed)
            throw new Exception($"Failed to parse {cell} to {propertyDetail.PropertyType.Name}");
        return value;
    }

    private static PropertySomething GetIt(Type pt)
    {
        if(pt == typeof(string))
            return new(null, false, false);
        if(pt == typeof(short) || pt == typeof(int) || pt == typeof(long) || pt == typeof(decimal) || pt == typeof(double))
            return new(pt.GetTryParseMethod(), true, false);
        if(pt == typeof(short?) || pt == typeof(int?) || pt == typeof(long?) || pt == typeof(decimal?) || pt == typeof(double?))
            return new(pt.GenericTypeArguments[0].GetTryParseMethod(), true, true);
        if(pt == typeof(bool) || pt == typeof(DateTime))
            return new(pt.GetTryParseMethod(), false, false);
        if(pt == typeof(bool?) || pt == typeof(DateTime?))
            return new(pt.GenericTypeArguments[0].GetTryParseMethod(), false, true);
        throw new Exception($"{pt.FullName} is not supported. If you need support for this type, please create an issue in GitHub");
    }

    private record PropertySomething(MethodInfo? TryParseMethod, bool IsNumber, bool IsNullable);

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

            PropertySomething ps = GetIt(propertyInfo.PropertyType);

            dictionary[column.Position] = new PropertyDetail(column.Position, setMethod, propertyInfo.PropertyType, ps.TryParseMethod, ps.IsNumber, ps.IsNullable, propertyInfo.Name);
        }
        return dictionary;
    }
}