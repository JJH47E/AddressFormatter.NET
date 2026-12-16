using AddressFormatter.DataBuilder.Models;

namespace AddressFormatter.DataBuilder.Converters;

internal static class AbbreviationsConverter
{
    /// <summary>
    /// Converts one YAML file per language (e.g. <c>en.yaml</c>) into a map keyed by the upper-case language code.
    /// </summary>
    public static Dictionary<string, ComponentReplacements[]> Convert(IEnumerable<YamlFile> files) =>
        files.ToDictionary(
            file => Path.GetFileNameWithoutExtension(file.Name).ToUpperInvariant(),
            file => Yaml.Deserializer
                .Deserialize<Dictionary<string, Dictionary<string, string>>>(file.Content)
                .Select(component => new ComponentReplacements(
                    component.Key,
                    [.. component.Value.Select(r => new ComponentReplacement(r.Key, r.Value))]))
                .ToArray());
}
