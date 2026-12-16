using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class AbbreviationsConverter
{
    public string ExtractData(YamlFileData[] yamlFiles)
    {
        var abbreviationMap = new Dictionary<string, ComponentReplacements[]>();
        var deserializer = new DeserializerBuilder().Build();

        foreach (var yamlFile in yamlFiles)
        {
            var countryMap = deserializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(yamlFile.FileContent);
            var convertedMap = countryMap.Select(kvp => new ComponentReplacements
            {
                Component = kvp.Key,
                Replacements = kvp.Value.Select(kvp2 => new ComponentReplacement
                {
                    Src = kvp2.Key,
                    Dest = kvp2.Value
                }).ToArray()
            }).ToArray();
            
            var countryName = Path.GetFileNameWithoutExtension(yamlFile.FileName);

            abbreviationMap[countryName.ToUpper()] = convertedMap;
        }
        

        return JsonSerializer.Serialize(abbreviationMap, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        });
    }
}

public class ComponentReplacements
{
    [JsonPropertyName("component")]
    public string Component { get; set; }
    [JsonPropertyName("replacements")]
    public ComponentReplacement[] Replacements { get; set; }
}

public class ComponentReplacement
{
    [JsonPropertyName("src")]
    public string Src { get; set; }
    [JsonPropertyName("dest")]
    public string Dest { get; set; }
}