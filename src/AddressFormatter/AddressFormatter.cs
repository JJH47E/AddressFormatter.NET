using System.Collections.Generic;
using System.Text.Json.Serialization;
using AddressFormatter.Configuration;

namespace AddressFormatter
{
    public class AddressFormatter
    {
        /// <summary>
        /// Returns the country code for the given address, if none can be found the fallback is returned
        /// </summary>
        /// <param name="input">The input address</param>
        /// <param name="fallbackCountryCode">Optional country code to return if none can be resolved</param>
        /// <returns></returns>
        public Address DetermineCountryCode(Address input, string? fallbackCountryCode)
        {
            var countryCode = input.CountryCode?.ToUpper();

            if (!FormatterConfiguration.Templates.ContainsKey(countryCode) && !string.IsNullOrWhiteSpace(fallbackCountryCode))
            {
                countryCode = fallbackCountryCode.ToUpper();
            }

            if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Length != 2)
            {
                return input;
            }

            if (countryCode == "UK")
            {
                countryCode = "GB";
            }

            if (FormatterConfiguration.Templates.TryGetValue(countryCode, out var template) && !string.IsNullOrWhiteSpace(template.UseCountry))
            {
                var oldCountryCode = countryCode;
                countryCode = template.UseCountry.ToUpper();

                if (FormatterConfiguration.Templates.TryGetValue(oldCountryCode, out var oldTemplate) &&
                    !string.IsNullOrWhiteSpace(oldTemplate.ChangeCountry))
                {
                    var newCountry = oldTemplate.ChangeCountry;
                    
                    // need to do some reflection to access property by name here I reckon
                }
            }
        }
    }
}