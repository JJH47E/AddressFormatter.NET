using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class StateCodesConverter
{
    public string ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        
        var countryMap = deserializer.Deserialize<Dictionary<string, Dictionary<string, object>>>(yamlInput);
        var convertedMap = new Dictionary<string, StateCode[]>();

        foreach (var kvp in countryMap)
        {
            convertedMap[kvp.Key] = kvp.Value
                .Select(kvp2 => new StateCode()
                    {
                        Key = kvp2.Key,
                        Name = kvp2.Value
                    })
                .ToArray();
        }

        return JsonSerializer.Serialize(convertedMap, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    public class StateCode
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }
        [JsonPropertyName("name")]
        public object Name { get; set; }
    }
}