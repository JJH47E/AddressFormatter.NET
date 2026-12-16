using System.Text.RegularExpressions;

namespace AddressFormatter.DataBuilder.Converters;

internal static partial class CountryCodeConverter
{
    /// <summary>
    /// Country names are stored as YAML comments (<c>AD: # Andorra</c>), so promote them to values before parsing.
    /// </summary>
    public static Dictionary<string, string> Convert(string yaml) =>
        Yaml.Deserializer.Deserialize<Dictionary<string, string>>(CommentedValue().Replace(yaml, ": $1"));

    [GeneratedRegex(@":\s*#\s*(.*)", RegexOptions.Multiline)]
    private static partial Regex CommentedValue();
}
