using System.Text.Encodings.Web;
using System.Text.Json;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class GeneralDataConverter
{
    public string ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        
        var dataMap = deserializer.Deserialize<Dictionary<string, object>>(yamlInput);

        return JsonSerializer.Serialize(dataMap, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
}