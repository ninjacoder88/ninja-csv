using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace Ninjasoft.Csv;

public class CsvReader
{
    public IEnumerable<T> Read<T>(string filePath)
    {
        if(string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException(nameof(filePath));

        if(!File.Exists(filePath))
            throw new FileNotFoundException($"The file path {filePath} does not exist");

        //options
        int rowsToSkip = 0;
        string delimiter = ",";
        bool containsQuotes = false;

        Type targetType = typeof(T);
        PropertyInfo[] publicProperties = targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        Dictionary<int, Tuple<Column, PropertyInfo>> positionToInfoDictionary = [];
        foreach(PropertyInfo propertyInfo in publicProperties)
        {
            Column? column = propertyInfo.GetCustomAttribute<Column>();
            if(column == null)
                continue;

            if(column.Position < 0)
                continue;

            positionToInfoDictionary[column.Position] = new Tuple<Column, PropertyInfo>(column, propertyInfo);
        }

        int lineNumber = 0;
        IEnumerable<T> items = [];
        using(StreamReader reader = new(filePath))
        {
            while(reader.Peek() >= 0)
            {
                string? line = reader.ReadLine();

                if(lineNumber <= rowsToSkip)
                {
                    lineNumber++;
                    continue;
                }

                if(string.IsNullOrWhiteSpace(line))
                {
                    lineNumber++;
                    continue;
                }

                lineNumber++;

                string[] splitLine;
                if(!containsQuotes)
                    splitLine = line.Split(delimiter, StringSplitOptions.None);
                else
                {
                    splitLine = [];                    
                }

                
                foreach(KeyValuePair<int, Tuple<Column, PropertyInfo>> kvp in positionToInfoDictionary)
                {
                    int position = kvp.Key;
                    if(splitLine.Length - 1 < position)
                        continue;

                    string cell = splitLine[position];
                    if(string.IsNullOrWhiteSpace(cell))
                    {
                        //TODO: deal with this
                        Activator.CreateInstance(kvp.Value.Item2.PropertyType);
                        continue;
                    }

                    T instance = Activator.CreateInstance<T>();
                    if(instance == null)
                        throw new Exception();

                    MethodInfo? setMethod = instance.GetType().GetProperty(kvp.Value.Item2.Name)?.GetSetMethod();
                    if(setMethod == null)
                        throw new Exception();

                    object? value;
                    switch(kvp.Value.Item2.PropertyType.FullName)
                    {
                        case TypeFullName.String:
                            value = cell;
                            break;
                        case TypeFullName.Int32:
                        case TypeFullName.Int64:
                        case TypeFullName.Int16:
                        case TypeFullName.Decimal:
                        case TypeFullName.Double:
                        case TypeFullName.Boolean:
                        case TypeFullName.DateTime:
                            value = FindAndInvokeTryParse(cell, kvp.Value.Item2.PropertyType);
                            break;
                        case TypeFullName.NullableInt32:
                            if(cell.Equals("null", StringComparison.CurrentCultureIgnoreCase))
                                value = null;
                            else
                                value = FindAndInvokeTryParse(cell, kvp.Value.Item2.PropertyType);
                            break;
                        default:
                            throw new Exception($"{kvp.Value.Item2.PropertyType.FullName} is not supported. If you need support for this type, please create an issue in GitHub");
                    }

                    
                    setMethod.Invoke(instance, [value]);
                }
                
            }
            return items;
        }
    }

    private static object? FindAndInvokeTryParse(string cell, Type type)
    {
        MethodInfo? tryParseMethod = type.GetTryParseMethod() ?? throw new InvalidOperationException("");
        tryParseMethod.InvokeTryParseMethod(cell, out object? value);
        return value;
    }
}

internal static class TypeExtensions
{
    public static MethodInfo? GetTryParseMethod(this Type type) =>
        type.GetMethod("TryParse", [typeof(string), type.MakeByRefType()]);

    public static bool InvokeTryParseMethod(this MethodInfo methodInfo, string str, out object? value)
    {
        value = null;
        object?[] parameters = [str, null];
        object result = methodInfo.Invoke(null, parameters);
        if(result == null)
            throw new Exception();
        bool bResult = (bool)result;
        if (bResult)
            value = parameters[1];
        return bResult;
    }
}

public class Column : Attribute
{
    public Column(int position, string? headerName = null)
    {
        if(position < 0)
            throw new ArgumentException($"{position} cannot be negative");

        Position = position;
        HeaderName = headerName;
    }

    public int Position { get; }

    public string? HeaderName { get; }
}

internal static class TypeFullName
{
    public const string Int16 = "System.Int16";
    public const string Int32 = "System.Int32";
    public const string Int64 = "System.Int64";
    public const string Double = "System.Double";
    public const string Decimal = "System.Decimal";
    public const string Boolean = "System.Boolean";
    public const string String = "System.String";
    public const string DateTime = "System.DateTime";
    public const string NullableInt32 = "System.Nullable`1[[System.Int32, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
    public const string NullableDouble = "System.Nullable`1[[System.Double, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
    public const string NullableDecimal = "System.Nullable`1[[System.Decimal, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
    public const string NullableInt64 = "System.Nullable`1[[System.Int64, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
    public const string NullableBoolean = "System.Nullable`1[[System.Boolean, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
    public const string NullableDateTime = "System.Nullable`1[[System.DateTime, System.Private.CoreLib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]";
}