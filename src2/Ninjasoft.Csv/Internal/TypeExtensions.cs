using System.Reflection;

namespace Ninjasoft.Csv.Internal;

internal static class TypeExtensions
{
    public static MethodInfo? GetTryParseMethod(this Type type) =>
        type.GetMethod("TryParse", [typeof(string), type.MakeByRefType()]);

    public static bool InvokeTryParseMethod(this MethodInfo methodInfo, string str, out object? value)
    {
        value = null;
        object?[] parameters = [str, null];
        object? result = methodInfo.Invoke(null, parameters);
        if(result == null)
            throw new Exception();
        bool bResult = (bool)result;
        if (bResult)
            value = parameters[1];
        return bResult;
    }
}