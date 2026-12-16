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
            if (string.IsNullOrWhiteSpace(input.Road) && string.IsNullOrWhiteSpace(input.Postcode))
            {
                return template.FallbackTemplate ?? Templates["default"].FallbackTemplate!;
            }

            return template.AddressTemplate ?? Templates["default"].AddressTemplate!;
        }
    }
}