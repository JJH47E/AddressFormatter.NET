using System.Collections.Generic;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core.Configuration
{
    public class Address
    {
        // Base component names
        public string? HouseNumber { get; set; }
        public string? House { get; set; }
        public string? Road { get; set; }
        public string? Place { get; set; }
        public string? Hamlet { get; set; }
        public string? Village { get; set; }
        public string? Neighbourhood { get; set; }
        public string? PostalCity { get; set; }
        public string? City { get; set; }
        public string? Municipality { get; set; }
        public string? County { get; set; }
        public string? StateDistrict { get; set; }
        public string? Postcode { get; set; }
        public string? State { get; set; }
        public string? Region { get; set; }
        public string? Island { get; set; }
        public string? Archipelago { get; set; }
        public string? Country { get; set; }
        public string? CountryCode { get; set; }
        public string? Continent { get; set; }

        // Component name aliases
        // house_number
        public string? StreetNumber { get; set; }
        // house
        public string? Building { get; set; }
        public string? PublicBuilding { get; set; }
        public string? IsolatedDwelling { get; set; }
        // road
        public string? Footway { get; set; }
        public string? Street { get; set; }
        public string? StreetName { get; set; }
        public string? Path { get; set; }
        public string? Pedestrian { get; set; }
        public string? RoadReference { get; set; }
        public string? RoadReferenceIntl { get; set; }
        public string? Square { get; set; }
        // place
        public string? Farmland { get; set; }
        public string? Allotments { get; set; }
        // hamlet
        public string? Locality { get; set; }
        public string? Croft { get; set; }
        // neighbourhood
        public string? Suburb { get; set; }
        public string? CityDistrict { get; set; }
        public string? Commune { get; set; }
        public string? District { get; set; }
        public string? Quarter { get; set; }
        public string? Borough { get; set; }
        public string? CityBlock { get; set; }
        public string? Residential { get; set; }
        public string? Commercial { get; set; }
        public string? Industrial { get; set; }
        public string? Houses { get; set; }
        public string? Subdistrict { get; set; }
        public string? Subdivision { get; set; }
        public string? Ward { get; set; }
        // city
        public string? Town { get; set; }
        public string? Township { get; set; }
        // municipality
        public string? LocalAdministrativeArea { get; set; }
        public string? Area { get; set; }
        public string? Subcounty { get; set; }
        // county
        public string? CountyCode { get; set; }
        public string? Department { get; set; }
        // postcode
        public string? PostalCode { get; set; }
        public string? PartialPostcode { get; set; }
        // state
        public string? Province { get; set; }
        public string? StateCode { get; set; }
        public string? Territory { get; set; }
        // region
        public string? Oblast { get; set; }
        public string? Raion { get; set; }
        // country
        public string? CountryName { get; set; }

        // Custom components
        public Dictionary<string, string?> CustomComponents { get; set; } = new Dictionary<string, string?>();

        internal InternalAddress ToInternalAddress()
        {
            var result = new InternalAddress(8);

            // Base component names
            if (HouseNumber != null) result["house_number"] = HouseNumber;
            if (House != null) result["house"] = House;
            if (Road != null) result["road"] = Road;
            if (Place != null) result["place"] = Place;
            if (Hamlet != null) result["hamlet"] = Hamlet;
            if (Village != null) result["village"] = Village;
            if (Neighbourhood != null) result["neighbourhood"] = Neighbourhood;
            if (PostalCity != null) result["postal_city"] = PostalCity;
            if (City != null) result["city"] = City;
            if (Municipality != null) result["municipality"] = Municipality;
            if (County != null) result["county"] = County;
            if (StateDistrict != null) result["state_district"] = StateDistrict;
            if (Postcode != null) result["postcode"] = Postcode;
            if (State != null) result["state"] = State;
            if (Region != null) result["region"] = Region;
            if (Island != null) result["island"] = Island;
            if (Archipelago != null) result["archipelago"] = Archipelago;
            if (Country != null) result["country"] = Country;
            if (CountryCode != null) result["country_code"] = CountryCode;
            if (Continent != null) result["continent"] = Continent;

            // Component name aliases
            // house_number
            if (StreetNumber != null) result["street_number"] = StreetNumber;
            // house
            if (Building != null) result["building"] = Building;
            if (PublicBuilding != null) result["public_building"] = PublicBuilding;
            if (IsolatedDwelling != null) result["isolated_dwelling"] = IsolatedDwelling;
            // road
            if (Footway != null) result["footway"] = Footway;
            if (Street != null) result["street"] = Street;
            if (StreetName != null) result["street_name"] = StreetName;
            if (Path != null) result["path"] = Path;
            if (Pedestrian != null) result["pedestrian"] = Pedestrian;
            if (RoadReference != null) result["road_reference"] = RoadReference;
            if (RoadReferenceIntl != null) result["road_reference_intl"] = RoadReferenceIntl;
            if (Square != null) result["square"] = Square;
            // place
            if (Farmland != null) result["farmland"] = Farmland;
            if (Allotments != null) result["allotments"] = Allotments;
            // hamlet
            if (Locality != null) result["locality"] = Locality;
            if (Croft != null) result["croft"] = Croft;
            // neighbourhood
            if (Suburb != null) result["suburb"] = Suburb;
            if (CityDistrict != null) result["city_district"] = CityDistrict;
            if (Commune != null) result["commune"] = Commune;
            if (District != null) result["district"] = District;
            if (Quarter != null) result["quarter"] = Quarter;
            if (Borough != null) result["borough"] = Borough;
            if (CityBlock != null) result["city_block"] = CityBlock;
            if (Residential != null) result["residential"] = Residential;
            if (Commercial != null) result["commercial"] = Commercial;
            if (Industrial != null) result["industrial"] = Industrial;
            if (Houses != null) result["houses"] = Houses;
            if (Subdistrict != null) result["subdistrict"] = Subdistrict;
            if (Subdivision != null) result["subdivision"] = Subdivision;
            if (Ward != null) result["ward"] = Ward;
            // city
            if (Town != null) result["town"] = Town;
            if (Township != null) result["township"] = Township;
            // municipality
            if (LocalAdministrativeArea != null) result["local_administrative_area"] = LocalAdministrativeArea;
            if (Area != null) result["area"] = Area;
            if (Subcounty != null) result["subcounty"] = Subcounty;
            // county
            if (CountyCode != null) result["county_code"] = CountyCode;
            if (Department != null) result["department"] = Department;
            // postcode
            if (PostalCode != null) result["postal_code"] = PostalCode;
            if (PartialPostcode != null) result["partial_postcode"] = PartialPostcode;
            // state
            if (Province != null) result["province"] = Province;
            if (StateCode != null) result["state_code"] = StateCode;
            if (Territory != null) result["territory"] = Territory;
            // region
            if (Oblast != null) result["oblast"] = Oblast;
            if (Raion != null) result["raion"] = Raion;
            // country
            if (CountryName != null) result["country_name"] = CountryName;

            foreach (var kvp in CustomComponents)
            {
                if (kvp.Value != null) result[kvp.Key] = kvp.Value;
            }

            return result;
        }
    }
}