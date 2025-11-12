using System.Linq;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

namespace AddressFormatter.Core
{
    public class AddressFormatter : IAddressFormatter
    {
        public static string FormatAddress(Address input, AddressFormatterOptions? options = null)
        {
            var realInput = input.ToInternalAddress();

            if (!string.IsNullOrWhiteSpace(options?.CountryCode))
            {
                realInput.CountryCode = options.CountryCode;
            }

            realInput = AddressHelpers.DetermineCountryCode(realInput, options?.FallbackCountryCode);

            if ((options?.AppendCountry ?? false) && string.IsNullOrWhiteSpace(realInput.Country) &&
                !string.IsNullOrWhiteSpace(realInput.CountryCode) &&
                CountryNames.TryGetValue(realInput.CountryCode, out var countryName))
            {
                realInput.Country = countryName;
            }

            realInput = AddressHelpers.ApplyAliases(realInput);
            var template = TemplateHelpers.FindTemplate(realInput);
            realInput = AddressCleaner.CleanupInput(realInput, template.Replace, options);
            var result = Renderer.Render(template, realInput);
            
            return result;
        }

        public static string[] FormatAddressLines(Address input, AddressFormatterOptions? options = null)
        {
            var result = FormatAddress(input, options);

            return result.Split('\n').Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
        }
        
        public string Format(Address input, AddressFormatterOptions? options = null) => FormatAddress(input, options);
        public string[] FormatLines(Address input, AddressFormatterOptions? options = null) => FormatAddressLines(input, options);
    }
}