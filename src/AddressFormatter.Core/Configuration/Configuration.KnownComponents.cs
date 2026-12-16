using System;
using System.Collections.Generic;
using System.Linq;

namespace AddressFormatter.Core.Configuration
{
    internal static partial class Configuration
    {
        public static readonly HashSet<string> KnownComponents =
            new HashSet<string>(Aliases.Select(x => x.Alias), StringComparer.Ordinal);
    }
}
