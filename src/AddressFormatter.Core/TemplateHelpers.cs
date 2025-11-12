using System.Linq;
using System.Runtime.CompilerServices;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    internal static class TemplateHelpers
    {
        internal static Template FindTemplate(InternalAddress input)
        {
            return !string.IsNullOrWhiteSpace(input.CountryCode) && Templates.TryGetValue(input.CountryCode, out var template) ?
                template : 
                Templates["default"];
        }

        internal static string ChooseTemplateText(Template template, InternalAddress input)
        {
            var selected = template.AddressTemplate ?? Templates["default"].AddressTemplate!;
            var required = new[] { "road", "postcode" };
            var missingValuesCount = required.Count(r => string.IsNullOrWhiteSpace(input[r]));

            if (missingValuesCount == 2)
            {
                selected = template.FallbackTemplate ?? Templates["default"].FallbackTemplate!;
            }

            return selected;
        }
    }
}