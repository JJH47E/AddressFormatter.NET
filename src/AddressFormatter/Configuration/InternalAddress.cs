using System.Collections.Generic;

namespace AddressFormatter.Configuration
{
    internal class InternalAddress : Dictionary<string, string?>
    {
        public string? HouseNumber
        {
            get => this["houseNumber"];
            set => this["houseNumber"] = value;
        }
        public string? Road
        {
            get => this["road"];
            set => this["road"] = value;
        }
        public string? Neighbourhood
        {
            get => this["neighbourhood"];
            set => this["neighbourhood"] = value;
        }
        public string? City
        {
            get => this["city"];
            set => this["city"] = value;
        }
        public string? Postcode
        {
            get => this["postcode"];
            set => this["postcode"] = value;
        }
        public string? County
        {
            get => this["county"];
            set => this["county"] = value;
        }
        public string? State
        {
            get => this["state"];
            set => this["state"] = value;
        }
        public string? Country
        {
            get => this["country"];
            set => this["country"] = value;
        }
        public string? CountryCode
        {
            get => this["countryCode"];
            set => this["countryCode"] = value;
        }
    }
}