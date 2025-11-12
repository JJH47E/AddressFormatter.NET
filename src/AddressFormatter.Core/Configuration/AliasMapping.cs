namespace AddressFormatter.Core.Configuration
{
    public class AliasMapping
    {
        public string Alias { get; set; } = null!;
        public string Name { get; set; } = null!;

        public static AliasMapping District => new AliasMapping
        {
            Alias = "district",
            Name = "state_district"
        };
    }
}