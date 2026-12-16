using System;
using System.Collections.Generic;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

namespace AddressFormatter.Core
{
    public class AddressFormatter : IAddressFormatter
    {
        /// <summary>
        /// Formats the given address
        /// </summary>
        /// <param name="input">The address to format</param>
        /// <param name="options">Optional options for formatting</param>
        /// <returns></returns>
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

        /// <summary>
        /// Formats the given address and returns the result as an array of the address lines
        /// </summary>
        /// <param name="input">The address to format</param>
        /// <param name="options">Optional options for formatting</param>
        /// <returns></returns>
        public static string[] FormatAddressLines(Address input, AddressFormatterOptions? options = null)
        {
            var result = FormatAddress(input, options);
            var rawLines = result.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>(rawLines.Length);

            foreach (var line in rawLines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    lines.Add(line);
                }
            }

            return lines.ToArray();
        }

        /// <summary>
        /// Formats the given address
        /// </summary>
        /// <param name="input">The address to format</param>
        /// <param name="options">Optional options for formatting</param>
        /// <returns></returns>
        public string Format(Address input, AddressFormatterOptions? options = null) => FormatAddress(input, options);

        /// <summary>
        /// Formats the given address and returns the result as an array of the address lines
        /// </summary>
        /// <param name="input">The address to format</param>
        /// <param name="options">Optional options for formatting</param>
        /// <returns></returns>
        public string[] FormatLines(Address input, AddressFormatterOptions? options = null) => FormatAddressLines(input, options);
    }
}