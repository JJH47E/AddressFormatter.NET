namespace AddressFormatter.Core.Configuration
{
    public class AddressFormatterOptions
    {
        public bool Abbreviate { get; set; } = false;
        public bool AppendCountry { get; set; } = false;
        public bool CleanupPostcode { get; set; } = true;
        public string? CountryCode { get; set; }
        public string? FallbackCountryCode { get; set; }
    }
}