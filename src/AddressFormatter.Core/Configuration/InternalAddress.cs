using System;
using System.Collections.Generic;

namespace AddressFormatter.Core.Configuration
{
    internal sealed class InternalAddress : Dictionary<string, string?>
    {
        public InternalAddress() : base(StringComparer.Ordinal)
        {
        }

        public InternalAddress(int capacity) : base(capacity, StringComparer.Ordinal)
        {
        }

        // Base component names
        public string? HouseNumber
        {
            get => this.GetValueOrDefault("house_number");
            set => this["house_number"] = value;
        }
        public string? House
        {
            get => this.GetValueOrDefault("house");
            set => this["house"] = value;
        }
        public string? Road
        {
            get => this.GetValueOrDefault("road");
            set => this["road"] = value;
        }
        public string? Place
        {
            get => this.GetValueOrDefault("place");
            set => this["place"] = value;
        }
        public string? Hamlet
        {
            get => this.GetValueOrDefault("hamlet");
            set => this["hamlet"] = value;
        }
        public string? Village
        {
            get => this.GetValueOrDefault("village");
            set => this["village"] = value;
        }
        public string? Neighbourhood
        {
            get => this.GetValueOrDefault("neighbourhood");
            set => this["neighbourhood"] = value;
        }
        public string? PostalCity
        {
            get => this.GetValueOrDefault("postal_city");
            set => this["postal_city"] = value;
        }
        public string? City
        {
            get => this.GetValueOrDefault("city");
            set => this["city"] = value;
        }
        public string? Municipality
        {
            get => this.GetValueOrDefault("municipality");
            set => this["municipality"] = value;
        }
        public string? County
        {
            get => this.GetValueOrDefault("county");
            set => this["county"] = value;
        }
        public string? StateDistrict
        {
            get => this.GetValueOrDefault("state_district");
            set => this["state_district"] = value;
        }
        public string? Postcode
        {
            get => this.GetValueOrDefault("postcode");
            set => this["postcode"] = value;
        }
        public string? State
        {
            get => this.GetValueOrDefault("state");
            set => this["state"] = value;
        }
        public string? Region
        {
            get => this.GetValueOrDefault("region");
            set => this["region"] = value;
        }
        public string? Island
        {
            get => this.GetValueOrDefault("island");
            set => this["island"] = value;
        }
        public string? Archipelago
        {
            get => this.GetValueOrDefault("archipelago");
            set => this["archipelago"] = value;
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
        public string? Continent
        {
            get => this.GetValueOrDefault("continent");
            set => this["continent"] = value;
        }

        // Component name aliases
        // house_number
        public string? StreetNumber
        {
            get => this.GetValueOrDefault("street_number");
            set => this["street_number"] = value;
        }
        // house
        public string? Building
        {
            get => this.GetValueOrDefault("building");
            set => this["building"] = value;
        }
        public string? PublicBuilding
        {
            get => this.GetValueOrDefault("public_building");
            set => this["public_building"] = value;
        }
        public string? IsolatedDwelling
        {
            get => this.GetValueOrDefault("isolated_dwelling");
            set => this["isolated_dwelling"] = value;
        }
        // road
        public string? Footway
        {
            get => this.GetValueOrDefault("footway");
            set => this["footway"] = value;
        }
        public string? Street
        {
            get => this.GetValueOrDefault("street");
            set => this["street"] = value;
        }
        public string? StreetName
        {
            get => this.GetValueOrDefault("street_name");
            set => this["street_name"] = value;
        }
        public string? Path
        {
            get => this.GetValueOrDefault("path");
            set => this["path"] = value;
        }
        public string? Pedestrian
        {
            get => this.GetValueOrDefault("pedestrian");
            set => this["pedestrian"] = value;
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
        public string? Square
        {
            get => this.GetValueOrDefault("square");
            set => this["square"] = value;
        }
        // place
        public string? Farmland
        {
            get => this.GetValueOrDefault("farmland");
            set => this["farmland"] = value;
        }
        public string? Allotments
        {
            get => this.GetValueOrDefault("allotments");
            set => this["allotments"] = value;
        }
        // hamlet
        public string? Locality
        {
            get => this.GetValueOrDefault("locality");
            set => this["locality"] = value;
        }
        public string? Croft
        {
            get => this.GetValueOrDefault("croft");
            set => this["croft"] = value;
        }
        // neighbourhood
        public string? Suburb
        {
            get => this.GetValueOrDefault("suburb");
            set => this["suburb"] = value;
        }
        public string? CityDistrict
        {
            get => this.GetValueOrDefault("city_district");
            set => this["city_district"] = value;
        }
        public string? Commune
        {
            get => this.GetValueOrDefault("commune");
            set => this["commune"] = value;
        }
        public string? District
        {
            get => this.GetValueOrDefault("district");
            set => this["district"] = value;
        }
        public string? Quarter
        {
            get => this.GetValueOrDefault("quarter");
            set => this["quarter"] = value;
        }
        public string? Borough
        {
            get => this.GetValueOrDefault("borough");
            set => this["borough"] = value;
        }
        public string? CityBlock
        {
            get => this.GetValueOrDefault("city_block");
            set => this["city_block"] = value;
        }
        public string? Residential
        {
            get => this.GetValueOrDefault("residential");
            set => this["residential"] = value;
        }
        public string? Commercial
        {
            get => this.GetValueOrDefault("commercial");
            set => this["commercial"] = value;
        }
        public string? Industrial
        {
            get => this.GetValueOrDefault("industrial");
            set => this["industrial"] = value;
        }
        public string? Houses
        {
            get => this.GetValueOrDefault("houses");
            set => this["houses"] = value;
        }
        public string? Subdistrict
        {
            get => this.GetValueOrDefault("subdistrict");
            set => this["subdistrict"] = value;
        }
        public string? Subdivision
        {
            get => this.GetValueOrDefault("subdivision");
            set => this["subdivision"] = value;
        }
        public string? Ward
        {
            get => this.GetValueOrDefault("ward");
            set => this["ward"] = value;
        }
        // city
        public string? Town
        {
            get => this.GetValueOrDefault("town");
            set => this["town"] = value;
        }
        public string? Township
        {
            get => this.GetValueOrDefault("township");
            set => this["township"] = value;
        }
        // municipality
        public string? LocalAdministrativeArea
        {
            get => this.GetValueOrDefault("local_administrative_area");
            set => this["local_administrative_area"] = value;
        }
        public string? Area
        {
            get => this.GetValueOrDefault("area");
            set => this["area"] = value;
        }
        public string? Subcounty
        {
            get => this.GetValueOrDefault("subcounty");
            set => this["subcounty"] = value;
        }
        // county
        public string? CountyCode
        {
            get => this.GetValueOrDefault("county_code");
            set => this["county_code"] = value;
        }
        public string? Department
        {
            get => this.GetValueOrDefault("department");
            set => this["department"] = value;
        }
        // postcode
        public string? PostalCode
        {
            get => this.GetValueOrDefault("postal_code");
            set => this["postal_code"] = value;
        }
        public string? PartialPostcode
        {
            get => this.GetValueOrDefault("partial_postcode");
            set => this["partial_postcode"] = value;
        }
        // state
        public string? Province
        {
            get => this.GetValueOrDefault("province");
            set => this["province"] = value;
        }
        public string? StateCode
        {
            get => this.GetValueOrDefault("state_code");
            set => this["state_code"] = value;
        }
        public string? Territory
        {
            get => this.GetValueOrDefault("territory");
            set => this["territory"] = value;
        }
        // region
        public string? Oblast
        {
            get => this.GetValueOrDefault("oblast");
            set => this["oblast"] = value;
        }
        public string? Raion
        {
            get => this.GetValueOrDefault("raion");
            set => this["raion"] = value;
        }
        // country
        public string? CountryName
        {
            get => this.GetValueOrDefault("country_name");
            set => this["country_name"] = value;
        }

        public string? Attention
        {
            get => this.GetValueOrDefault("attention");
            set => this["attention"] = value;
        }
    }
}