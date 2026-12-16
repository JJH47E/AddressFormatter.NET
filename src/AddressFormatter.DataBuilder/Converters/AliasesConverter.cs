using AddressFormatter.DataBuilder.Models;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

/// <summary>
/// Converts the multi-document <c>components.yaml</c> into a flat list mapping every alias
/// (including the canonical name itself) to its canonical component name.
/// </summary>
internal static class AliasesConverter
{
    public static List<AliasMapping> Convert(string yaml)
    {
        List<AliasMapping> mappings = [];
        var parser = new Parser(new StringReader(yaml));

        parser.Consume<StreamStart>();

        while (!parser.TryConsume<StreamEnd>(out _))
        {
            if (Yaml.Deserializer.Deserialize<ComponentDocument?>(parser) is { Name: { Length: > 0 } name } document)
            {
                mappings.Add(new AliasMapping(name, name));
                mappings.AddRange(document.Aliases.Select(alias => new AliasMapping(alias, name)));
            }

            if (parser.Current is not StreamEnd)
            {
                parser.MoveNext();
            }
        }

        return mappings;
    }

    private sealed class ComponentDocument
    {
        [YamlMember(Alias = "name")]
        public string? Name { get; set; }

        [YamlMember(Alias = "aliases")]
        public List<string> Aliases { get; set; } = [];
    }
}
