using AddressFormatter.DataBuilder.Models;

namespace AddressFormatter.DataBuilder.Converters;

internal static class TemplateDataConverter
{
    /// <summary>
    /// Converts <c>countries/worldwide.yaml</c>, skipping the shared <c>generic*</c> / <c>fallback*</c> anchor entries.
    /// </summary>
    public static Dictionary<string, Template> Convert(string yaml) =>
        Yaml.Deserializer.Deserialize<Dictionary<string, object>>(yaml)
            .Where(kvp => !kvp.Key.Contains("generic") && !kvp.Key.Contains("fallback"))
            .ToDictionary(kvp => kvp.Key, kvp => ToTemplate((Dictionary<object, object>)kvp.Value));

    private static Template ToTemplate(Dictionary<object, object> values) => new()
    {
        AddressTemplate = values.GetValueOrDefault("address_template") as string,
        FallbackTemplate = values.GetValueOrDefault("fallback_template") as string,
        Replace = ToJaggedArray(values.GetValueOrDefault("replace")),
        PostFormatReplace = ToJaggedArray(values.GetValueOrDefault("postformat_replace")),
        UseCountry = values.GetValueOrDefault("use_country") as string,
        ChangeCountry = values.GetValueOrDefault("change_country") as string,
        AddComponent = values.GetValueOrDefault("add_component") as string,
    };

    private static string[][]? ToJaggedArray(object? value) => value switch
    {
        null => null,
        List<object> rows => [.. rows.Select(row => row is List<object> cells ? cells.Cast<string>().ToArray() : [])],
        _ => throw new InvalidDataException($"Expected a list of lists but found {value.GetType().Name}."),
    };
}
