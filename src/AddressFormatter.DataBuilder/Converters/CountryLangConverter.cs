namespace AddressFormatter.DataBuilder.Converters;

internal static class CountryLangConverter
{
    public static Dictionary<string, string[]> Convert(string yaml) =>
        Yaml.Deserializer.Deserialize<Dictionary<string, string>>(yaml)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Split(',').Select(lang => lang.ToUpperInvariant()).ToArray());
}
