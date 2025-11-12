namespace AddressFormatter.Core.Configuration
{
    public class ComponentReplacements
    {
        public string Component { get; set; } = null!;
        public ComponentReplacement[] Replacements { get; set; } = null!;
    }

    public class ComponentReplacement
    {
        public string Src { get; set; } = null!;
        public string Dest { get; set; } = null!;
    }
}