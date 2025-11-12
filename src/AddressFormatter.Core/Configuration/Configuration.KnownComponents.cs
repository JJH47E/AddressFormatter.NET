using System.Linq;

namespace AddressFormatter.Core.Configuration
{
    internal static partial class Configuration
    {
        public static readonly string[] KnownComponents = Aliases.Select(x => x.Alias).ToArray();
    }
}
