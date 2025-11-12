using System.Collections.Generic;

namespace AddressFormatter.Core.Configuration
{
    public class CodeMapping
    {
        public string Key { get; set; } = null!;
        public string? Name { get; set; }
        public Dictionary<string, string>? Names { get; set; }
    }
}