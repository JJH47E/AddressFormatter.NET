using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class AliasesConverter
{
    public string ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        var converted = new List<AliasMapping>();

        var parser = new Parser(new StringReader(yamlInput));

        parser.Consume<StreamStart>();

        while (!parser.TryConsume<StreamEnd>(out _))
        {
            var doc = deserializer.Deserialize<AliasDocument>(parser);

            if (doc is not null && !string.IsNullOrEmpty(doc.Name))
            {
                converted.Add(new AliasMapping
                {
                    Alias = doc.Name,
                    Name = doc.Name,
                });

                foreach (var alias in doc.Aliases)
                {
                    converted.Add(new AliasMapping
                    {
                        Alias = alias,
                        Name = doc.Name,
                    });
                }
            }
            
            if (parser.Current is not StreamEnd)
            {
                parser.MoveNext();
            }
        }


        return JsonSerializer.Serialize(converted, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
}

public class AliasMapping
{
    [JsonPropertyName("alias")]
    public string Alias { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
}

public class AliasDocument
{
    [YamlMember(Alias = "name")]
    public string Name { get; set; }
    [YamlMember(Alias = "aliases")]
    public List<string> Aliases { get; set; } = new List<string>();
}