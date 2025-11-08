using System;

namespace AddressFormatter.Configuration
{
    public class Address
    {
        public string? HouseNumber { get; set; }
        public string? Road { get; set; }
        public string? Neighbourhood { get; set; }
        public string? City { get; set; }
        public string? Postcode { get; set; }
        public string? County { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? CountryCode { get; set; }
        
        internal string? GetValueByName(string propertyName) => propertyName.ToLowerInvariant() switch
        {
            "state" => State,
            _ => throw new InvalidOperationException($"Case for {propertyName} is not supported.")
        };
        
        internal string? SetValueByName(string propertyName, string? propertyValue) => propertyName.ToLowerInvariant() switch
        {
            "state" => State,
            _ => throw new InvalidOperationException($"Case for {propertyName} is not supported.")
        };
    }
}