using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    internal static class AddressCleaner
    {
        internal static string? GetStateCode(string state, string? countryCode)
        {
            if (countryCode is null || !StateCodes.TryGetValue(countryCode, out var stateCodes))
            {
                return null;
            }
            
            var foundMapping = stateCodes.FirstOrDefault(e =>
            {
                if (e.Name != null && string.Equals(e.Name, state, StringComparison.CurrentCultureIgnoreCase))
                {
                    return true;
                }

                if (e.Names != null && e.Names.Values.Any(n =>  string.Equals(n, state, StringComparison.CurrentCultureIgnoreCase)))
                {
                    return true;
                }

                return false;
            });
            
            return foundMapping?.Key;
        }

        internal static string? GetCountyCode(string county, string? countryCode)
        {
            if (countryCode is null || !CountyCodes.TryGetValue(countryCode, out var countyCodes))
            {
                return null;
            }
            
            var foundMapping = countyCodes.FirstOrDefault(e =>
            {
                if (e.Name != null && string.Equals(e.Name, county, StringComparison.CurrentCultureIgnoreCase))
                {
                    return true;
                }

                if (e.Names != null && e.Names.Values.Any(n =>  n.IndexOf(county, StringComparison.CurrentCultureIgnoreCase) > -1))
                {
                    return true;
                }

                return false;
            });

            return foundMapping?.Key;
        }

        internal static InternalAddress CleanupInput(InternalAddress input, string[][]? replacements = null,
            AddressFormatterOptions? options = null)
        {
            if (!string.IsNullOrWhiteSpace(input.Country) && !string.IsNullOrWhiteSpace(input.State) &&
                int.TryParse(input.Country, out _))
            {
                input.Country = input.State;
                input.State = null;
            }
            
            if (replacements?.Any() ?? false)
            {
                foreach (var inputKey in input.Keys)
                {
                    foreach (var replacement in replacements)
                    {
                        var componentRegex = new Regex($"^{inputKey}=", RegexOptions.IgnoreCase | RegexOptions.Singleline);

                        if (componentRegex.IsMatch(replacement[0]))
                        {
                            var val = componentRegex.Replace(replacement[0], string.Empty);
                            var valRegex = new Regex(val);

                            if (!string.IsNullOrWhiteSpace(input[inputKey]) && valRegex.IsMatch(input[inputKey]!))
                            {
                                input[inputKey] = valRegex.Replace(input[inputKey] ?? string.Empty, replacement[1]);
                            }
                        }
                        else
                        {
                            var replacementRegex = new Regex(replacement[0]);
                            input[inputKey] = replacementRegex.Replace(input[inputKey] ?? string.Empty, replacement[1]);
                        }
                    }
                }
            }
            
            if (string.IsNullOrWhiteSpace(input.StateCode) && !string.IsNullOrWhiteSpace(input.State))
            {
                input.StateCode = GetStateCode(input.State, input.CountryCode);
                
                var washingtonRegex = new Regex(@"^washington,? d\.?c\.?$", RegexOptions.IgnoreCase | RegexOptions.Singleline);

                if (washingtonRegex.IsMatch(input.State))
                {
                    input.StateCode = "DC";
                    input.State = "District of Columbia";
                    input.City = "Washington";
                }
            }
            
            if (string.IsNullOrWhiteSpace(input.CountyCode) && !string.IsNullOrWhiteSpace(input.County))
            {
                input.CountyCode = GetCountyCode(input.County, input.CountryCode);
            }

            var unknownComponents = new List<string>();
            foreach (var inputKey in input.Keys)
            {
                if (KnownComponents.All(c => c != inputKey))
                {
                    unknownComponents.Add(inputKey);
                }
            }
            
            unknownComponents = unknownComponents.Where(x => !string.IsNullOrWhiteSpace(input[x])).ToList();

            if (unknownComponents.Any())
            {
                input.Attention = string.Join(", ", unknownComponents.Select(c => input[c]));
            }
            
            if (!string.IsNullOrWhiteSpace(input.Postcode) && (options?.CleanupPostcode ?? true))
            {
                var multiCodeRegex = new Regex(@"^(\d{5}),\d{5}");
                var postcodeRangeRegex = new Regex(@"\d+;\d+");
                var multiCodeMatch = multiCodeRegex.Match(input.Postcode);
                
                if (input.Postcode.Length > 20)
                {
                    input.Postcode = null;
                } else if (postcodeRangeRegex.IsMatch(input.Postcode))
                {
                    // OSM may use postcode ranges
                    input.Postcode = null;
                }
                else if (multiCodeMatch.Success)
                {
                    input.Postcode = multiCodeMatch.Groups[1].Value;
                }
            }

            if ((options?.Abbreviate ?? false) && !string.IsNullOrWhiteSpace(input.CountryCode) &&
                CountryToLang.TryGetValue(input.CountryCode, out var country2Lang))
            {
                foreach (var lang in country2Lang)
                {
                    if (Abbreviations.TryGetValue(lang, out var abbreviations))
                    {
                        foreach (var abbreviation in abbreviations)
                        {
                            if (!string.IsNullOrWhiteSpace(abbreviation.Component))
                            {
                                foreach (var replacement in abbreviation.Replacements)
                                {
                                    var replacementRegex = new Regex($@"(^|\\s){replacement.Src}\\b");
                                    input[abbreviation.Component] =
                                        replacementRegex.Replace(input[abbreviation.Component]!,
                                            $"$1${replacement.Dest}");
                                }
                            }
                        }
                    }
                }
            }
            
            // naive url cleanup, keys might have changed along the cleanup
            var urlRegex = new Regex(@"^https?:\/\/",  RegexOptions.IgnoreCase | RegexOptions.Singleline);
            foreach (var inputKey in input.Keys)
            {
                if (!string.IsNullOrWhiteSpace(input[inputKey]) && urlRegex.IsMatch(input[inputKey]!))
                {
                    input[inputKey] = null;
                }
            }
            
            return input;
        }
    }
}