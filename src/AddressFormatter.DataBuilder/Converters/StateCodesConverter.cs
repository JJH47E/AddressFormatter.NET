using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

public class StateCodesConverter
{
    public Dictionary<string, CodeMapping[]> ExtractData(string yamlInput)
    {
        var deserializer = new DeserializerBuilder().Build();
        
        var countryMap = deserializer.Deserialize<Dictionary<string, Dictionary<string, object>>>(yamlInput);
        var convertedMap = new Dictionary<string, CodeMapping[]>();
        

        foreach (var kvp in countryMap)
        {
            convertedMap[kvp.Key] = kvp.Value
                .Select(kvp2 =>
                {
                    Dictionary<string, string> names;
                    string name;
                    if (kvp2.Value is Dictionary<object, object> rawNames)
                    {
                        // Use LINQ to project the Dictionary<object, object> to Dictionary<string, string>
                        // This handles the necessary conversion of the keys/values to strings.
                        names = rawNames.ToDictionary(
                            k => k.Key.ToString()!, 
                            v => v.Value.ToString()!
                        );
                        name = null;
                    }
                    else
                    {
                        // Handle the simple string case (as you already do with 'Name')
                        name = kvp2.Value as string;
                        names = null;
                    }
                    
                    return new CodeMapping()
                    {
                        Key = kvp2.Key,
                        Name = name,
                        Names = names
                    };
                })
                .ToArray();
        }

        return convertedMap;
    }

    public class CodeMapping
    {
        public string Key { get; set; } public string? Name { get; set; }
        public Dictionary<string, string>? Names { get; set; }
    }
}