using System.Text.RegularExpressions;

namespace SupersetPoAuditor.Utils;

public static class PlaceholderValidator
{
    private static readonly Regex PlaceholderRegex = new(@"%\(([A-Za-z0-9_]+)\)[a-zA-Z]", RegexOptions.Compiled);

    public static HashSet<string> ExtractPlaceholders(string text)
    {
        if (string.IsNullOrEmpty(text))
            return new HashSet<string>();

        var matches = PlaceholderRegex.Matches(text);
        return matches.Select(m => m.Value).ToHashSet();
    }

    public static bool ValidatePlaceholders(string msgId, string msgStr, out HashSet<string> missing, out HashSet<string> extra)
    {
        var msgIdPlaceholders = ExtractPlaceholders(msgId);
        var msgStrPlaceholders = ExtractPlaceholders(msgStr);

        missing = msgIdPlaceholders.Except(msgStrPlaceholders).ToHashSet();
        extra = msgStrPlaceholders.Except(msgIdPlaceholders).ToHashSet();

        return missing.Count == 0 && extra.Count == 0;
    }
}

