namespace Ninjasoft.Csv.Internal;

internal static class StringExtensions
{
    public static string[] SplitConsideringQuotes(this string line, char delimiter)
    {
        List<string> stringitems = [];
        List<char> str = [];

        bool insideQuote = false;
        foreach(char c in line)
        {
            if(c == '"')
            {
                insideQuote = !insideQuote;
                continue;
            }

            if(c == delimiter)
            {
                if(insideQuote)
                {
                    str.Add(c);
                    continue;
                }

                stringitems.Add(new string([.. str]));
                str = [];
                continue;
            }

            str.Add(c);
        }

        if(str.Count > 0)
            stringitems.Add(new string([.. str]));

        return [.. stringitems];
    }
}
