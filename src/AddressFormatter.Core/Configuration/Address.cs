using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core.Configuration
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
        public string? StreetNumber { get; set; }
        public string? StreetName { get; set; }
        public string? PublicBuilding { get; set; }
        public string? RoadReference { get; set; }
        public string? RoadReferenceIntl { get; set; }
        public string? District { get; set; }
        public string? CityDistrict { get; set; }
        public string? LocalAdministrativeArea { get; set; }
        public string? CountyCode { get; set; }
        public string? StateDistrict { get; set; }
        public string? StateCode { get; set; }
        public string? CountryName { get; set; }
        public string? Village { get; set; }
        public string? Restaurant { get; set; }

        internal InternalAddress ToInternalAddress() => new InternalAddress
        {
            HouseNumber = HouseNumber,
            Road = Road,
            Neighbourhood = Neighbourhood,
            City = City,
            Postcode = Postcode,
            County = County,
            State = State,
            Country = Country,
            CountryCode = CountryCode,
            StreetNumber = StreetNumber,
            StreetName = StreetName,
            PublicBuilding = PublicBuilding,
            RoadReference = RoadReference,
            RoadReferenceIntl = RoadReferenceIntl,
            District = District,
            CityDistrict = CityDistrict,
            LocalAdministrativeArea = LocalAdministrativeArea,
            CountyCode = CountyCode,
            StateDistrict = StateDistrict,
            StateCode = StateCode,
            CountryName = CountryName,
            Village = Village,
            Restaurant = Restaurant
        };
    }
}