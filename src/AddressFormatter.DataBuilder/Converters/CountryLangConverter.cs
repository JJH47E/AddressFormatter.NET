using System.Text.Encodings.Web;
using System.Text.Json;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class CountryLangConverter
{
    public string ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        
        var countryMap = deserializer.Deserialize<Dictionary<string, string>>(yamlInput);
        var convertedMap = new Dictionary<string, string[]>();

        foreach (var kvp in countryMap)
        {
            convertedMap[kvp.Key] = kvp.Value.Split(',')
                .Select(x => x.ToUpper())
                .ToArray();
        }

        return JsonSerializer.Serialize(convertedMap, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
}