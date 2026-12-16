using AddressFormatter.DataBuilder.Models;

namespace AddressFormatter.DataBuilder.Converters;

/// <summary>
/// Converts <c>state_codes.yaml</c> / <c>county_codes.yaml</c>. Each code maps either to a single name
/// or to a dictionary of names keyed by language.
/// </summary>
internal static class StateCodesConverter
{
    public static Dictionary<string, CodeMapping[]> Convert(string yaml) =>
        Yaml.Deserializer.Deserialize<Dictionary<string, Dictionary<string, object>>>(yaml)
            .ToDictionary(
                country => country.Key,
                country => country.Value.Select(code => ToCodeMapping(code.Key, code.Value)).ToArray());

    private static CodeMapping ToCodeMapping(string key, object value) => value switch
    {
        Dictionary<object, object> names => new CodeMapping(
            key,
            Name: null,
            names.ToDictionary(n => n.Key.ToString()!, n => n.Value.ToString()!)),
        _ => new CodeMapping(key, value as string, Names: null),
    };
}
