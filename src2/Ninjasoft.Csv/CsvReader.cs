using System.Reflection;
using Ninjasoft.Csv.Internal;

namespace Ninjasoft.Csv;

public static class CsvReader
{
    public static IEnumerable<T> Read<T>(string filePath, CsvReaderOptions? options = null) where T : class
    {
        if(string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException(nameof(filePath));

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
                if(string.IsNullOrWhiteSpace(cell))
                    continue;

                object? value = GetCellValue(propertyDetail, cell);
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

            MethodInfo? tryParseMethod = null;
            switch(propertyInfo.PropertyType.FullName)
            {
                case TypeFullName.String:
                    break;
                case TypeFullName.Int16:
                case TypeFullName.Int32:
                case TypeFullName.Int64:
                case TypeFullName.Decimal:
                case TypeFullName.Double:
                case TypeFullName.Boolean:
                case TypeFullName.DateTime:
                case TypeFullName.NullableInt32:
                case TypeFullName.NullableInt64:
                case TypeFullName.NullableDecimal:
                case TypeFullName.NullableDouble:
                case TypeFullName.NullableBoolean:
                case TypeFullName.NullableDateTime:
                    tryParseMethod = propertyInfo.PropertyType.GetTryParseMethod();
                    break;
                default:
                    throw new Exception($"{propertyInfo.PropertyType.FullName} is not supported. If you need support for this type, please create an issue in GitHub");
            }
            
            dictionary[column.Position] = new PropertyDetail(column.Position, setMethod, propertyInfo.PropertyType, tryParseMethod);
        }
        return dictionary;
    }
}