namespace AddressFormatter.Core.Configuration
{
    public class Template
    {
        public string? AddressTemplate { get; set; }
        public string? FallbackTemplate { get; set; }
        public string[][]? Replace { get; set; }
        public string[][]? PostFormatReplace { get; set; }
        public string? UseCountry { get; set; }
        public string? ChangeCountry { get; set; }
        public string? AddComponent { get; set; }
    }
}