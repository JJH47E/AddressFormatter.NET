using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public partial class CountryCodeConverter
{
    public string ExtractData(string yamlInput)
    {
        var cleanedYaml = DataSanitizer().Replace(yamlInput, ": $1");

        var deserializer = new DeserializerBuilder().Build();
        
        var countryMap = deserializer.Deserialize<Dictionary<string, string>>(cleanedYaml);

        return JsonSerializer.Serialize(countryMap, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    [GeneratedRegex(@":\s*#\s*(.*)", RegexOptions.Multiline)]
    private static partial Regex DataSanitizer();
}