using System.Collections.Generic;

namespace AddressFormatter.Core.Configuration
{
    internal class InternalAddress : Dictionary<string, string?>
    {
        public string? HouseNumber
        {
            get => this.GetValueOrDefault("house_number");
            set => this["house_number"] = value;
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
            get => this.GetValueOrDefault("country_code");
            set => this["country_code"] = value;
        }
        
        public string? StreetNumber
        {
            get => this.GetValueOrDefault("street_number");
            set => this["street_number"] = value;
        }
        
        public string? StreetName
        {
            get => this.GetValueOrDefault("street_name");
            set => this["street_name"] = value;
        }
        
        public string? PublicBuilding
        {
            get => this.GetValueOrDefault("public_building");
            set => this["public_building"] = value;
        }
        
        public string? RoadReference
        {
            get => this.GetValueOrDefault("road_reference");
            set => this["road_reference"] = value;
        }
        
        public string? RoadReferenceIntl
        {
            get => this.GetValueOrDefault("road_reference_intl");
            set => this["road_reference_intl"] = value;
        }
        
        public string? District
        {
            get => this.GetValueOrDefault("district");
            set => this["district"] = value;
        }
        
        public string? CityDistrict
        {
            get => this.GetValueOrDefault("city_district");
            set => this["city_district"] = value;
        }
        
        public string? LocalAdministrativeArea
        {
            get => this.GetValueOrDefault("local_administrative_area");
            set => this["local_administrative_area"] = value;
        }
        
        public string? CountyCode
        {
            get => this.GetValueOrDefault("county_code");
            set => this["county_code"] = value;
        }
        
        public string? StateDistrict
        {
            get => this.GetValueOrDefault("state_district");
            set => this["state_district"] = value;
        }
        
        public string? StateCode
        {
            get => this.GetValueOrDefault("state_code");
            set => this["state_code"] = value;
        }
        
        public string? CountryName
        {
            get => this.GetValueOrDefault("country_name");
            set => this["country_name"] = value;
        }

        public string? Village
        {
            get => this.GetValueOrDefault("village");
            set => this["village"] = value;
        }

        public string? Restaurant
        {
            get => this.GetValueOrDefault("restaurant");
            set => this["restaurant"] = value;
        }

        public string? Attention
        {
            get => this.GetValueOrDefault("attention");
            set => this["attention"] = value;
        }
    }
}