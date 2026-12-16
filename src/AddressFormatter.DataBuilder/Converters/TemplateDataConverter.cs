using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class TemplateDataConverter
{
    public string ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        
        var dataMap = deserializer.Deserialize<Dictionary<string, object>>(yamlInput);
        var converted = new Dictionary<string, Template>();

        foreach (var kvp in dataMap)
        {
            if (kvp.Key.Contains("generic") || kvp.Key.Contains("fallback"))
            {
                continue;
            }
            
            var valueDict = (Dictionary<object, object>)kvp.Value;
            
            converted[kvp.Key] = new Template
            {
                AddressTemplate = valueDict.TryGetValue("address_template", out var addressTemplate) ? addressTemplate as string : null,
                FallbackTemplate = valueDict.TryGetValue("fallback_template", out var fallbackTemplate) ? fallbackTemplate as string : null,
                Replace = valueDict.TryGetValue("replace", out var replace) ? Extract2DArray<string>(replace) : null,
                PostFormatReplace = valueDict.TryGetValue("postformat_replace", out var postFormatReplace) ? Extract2DArray<string>(postFormatReplace) : null,
                UseCountry = valueDict.TryGetValue("use_country", out var useCountry) ? useCountry as string : null,
                ChangeCountry = valueDict.TryGetValue("change_country", out var changeCountry) ? changeCountry as string : null,
                AddComponent = valueDict.TryGetValue("add_component", out var addComponent) ? addComponent as string : null,
            };
        }

        return JsonSerializer.Serialize(converted, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    private T[][]? Extract2DArray<T>(object? obj)
    {
        if (obj is null) return null;

        return ((List<object>)obj).Select<object, T[]>(x =>
        {
            if (x is List<object> list)
            {
                return list.Select(c => (T)c).ToArray();
            }

            return [];
        }).ToArray();
    }

    public class Template
    {
        [YamlMember(Alias = "address_template")]
        [JsonPropertyName("address_template")]
        public string? AddressTemplate { get; set; }
        [YamlMember(Alias = "fallback_template")]
        [JsonPropertyName("fallback_template")]
        public string? FallbackTemplate { get; set; }
        [YamlMember(Alias = "replace")]
        [JsonPropertyName("replace")]
        public string[][]? Replace { get; set; }
        [YamlMember(Alias = "postformat_replace")]
        [JsonPropertyName("postformat_replace")]
        public string[][]? PostFormatReplace { get; set; }
        [YamlMember(Alias = "use_country")]
        [JsonPropertyName("use_country")]
        public string? UseCountry { get; set; }
        [YamlMember(Alias = "change_country")]
        [JsonPropertyName("change_country")]
        public string? ChangeCountry { get; set; }
        [YamlMember(Alias = "add_component")]
        [JsonPropertyName("add_component")]
        public string? AddComponent { get; set; }
    }
}