using YamlDotNet.Serialization;

namespace AddressFormatter.DataBuilder.Converters;

internal static class Yaml
{
    public static readonly IDeserializer Deserializer = new DeserializerBuilder().Build();
}
