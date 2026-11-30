namespace DockCommander.Core.Files;

public static class NameMask
{
    public static bool Matches(string pattern, string name, StringComparer comparer)
    {
        var ignoreCase = comparer.Equals("A", "a");
        var patterns = pattern.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return patterns.Any(item => System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(
            item == "*.*" ? "*" : item, name, ignoreCase));
    }

    /// <summary>
    /// Find Files matching: plain text is a substring of the full name; masks with * or ?
    /// keep wildcard semantics. Each semicolon-separated part is evaluated on its own.
    /// Selection masks elsewhere continue to use <see cref="Matches"/>.
    /// </summary>
    public static bool MatchesSearch(string pattern, string name, StringComparer comparer)
    {
        var ignoreCase = comparer.Equals("A", "a");
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var patterns = pattern.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (patterns.Length == 0) return false;
        return patterns.Any(item =>
        {
            if (item.Contains('*') || item.Contains('?'))
                return System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(
                    item == "*.*" ? "*" : item, name, ignoreCase);
            return name.Contains(item, comparison);
        });
    }
}
