using System.Text.Json.Serialization;

namespace AddressFormatter.Configuration
{
    public class Template
    {
        [JsonPropertyName("use_country")]
        public string? UseCountry { get; set; }
        [JsonPropertyName("change_country")]
        public string? ChangeCountry { get; set; }
        [JsonPropertyName("add_component")]
        public string? AddComponent { get; set; }
    }
}