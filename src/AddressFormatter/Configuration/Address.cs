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
            CountryCode = CountryCode
        };
    }
}