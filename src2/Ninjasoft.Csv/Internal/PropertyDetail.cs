using System.Reflection;

namespace Ninjasoft.Csv.Internal;

internal sealed record PropertyDetail(int ColumnNumber, MethodInfo SetMethod, Type PropertyType, MethodInfo? TryParseMethod);