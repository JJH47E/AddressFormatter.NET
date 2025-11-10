using System.Collections.Generic;

namespace AddressFormatter.Configuration
{
    internal class InternalAddress : Dictionary<string, string?>
    {
        public string? HouseNumber
        {
            get => this.GetValueOrDefault("houseNumber");
            set => this["houseNumber"] = value;
        }
        public string? Road
        {
            get => this.GetValueOrDefault("road");
            set => this["road"] = value;
        }
        public string? Neighbourhood
        {
            get => this.GetValueOrDefault("neighbourhood");
            set => this["neighbourhood"] = value;
        }
        public string? City
        {
            get => this.GetValueOrDefault("city");
            set => this["city"] = value;
        }
        public string? Postcode
        {
            get => this.GetValueOrDefault("postcode");
            set => this["postcode"] = value;
        }
        public string? County
        {
            get => this.GetValueOrDefault("county");
            set => this["county"] = value;
        }
        public string? State
        {
            get => this.GetValueOrDefault("state");
            set => this["state"] = value;
        }
        public string? Country
        {
            get => this.GetValueOrDefault("country");
            set => this["country"] = value;
        }
        public string? CountryCode
        {
            get => this.GetValueOrDefault("countryCode");
            set => this["countryCode"] = value;
        }
    }
}