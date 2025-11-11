using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Configuration;

using static AddressFormatter.Configuration.Configuration;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter
{
    public class AddressFormatter
    {
        private static readonly string[] KnownComponents = Aliases.Select(x => x.Alias).ToArray();
        private static readonly string[] ValidReplacementComponents = {"state"};
        private static readonly string[] SmallDistrictCountries =
        {
            "BR",
            "CR",
            "ES",
            "NI",
            "PY",
            "RO",
            "TG",
            "TM",
            "XK"
        };
        
        /// <summary>
        /// Returns the country code for the given address, if none can be found the fallback is returned
        /// </summary>
        /// <param name="input">The input address</param>
        /// <param name="fallbackCountryCode">Optional country code to return if none can be resolved</param>
        /// <returns></returns>
        internal InternalAddress DetermineCountryCode(InternalAddress input, string? fallbackCountryCode = null)
        {
            var countryCode = input.CountryCode?.ToUpper();

            if ((string.IsNullOrWhiteSpace(countryCode) || !Templates.ContainsKey(countryCode)) && !string.IsNullOrWhiteSpace(fallbackCountryCode))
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

            if (Templates.TryGetValue(countryCode, out var template) &&
                !string.IsNullOrWhiteSpace(template.UseCountry))
            {
                var oldCountryCode = countryCode;
                countryCode = template.UseCountry.ToUpper();

                if (Templates.TryGetValue(oldCountryCode, out var oldTemplate) &&
                    !string.IsNullOrWhiteSpace(oldTemplate.ChangeCountry))
                {
                    var newCountry = oldTemplate.ChangeCountry;
                    var componentRegex = new Regex(@"\$(\w*)");
                    var componentMatch = componentRegex.Match(newCountry);
                    
                    if (componentMatch.Success)
                    {
                        var componentKey = componentMatch.Groups[1].Value;
                        var componentValue = input[componentKey];

                        newCountry = componentRegex.Replace(newCountry, 
                            string.IsNullOrWhiteSpace(componentValue) ? 
                                string.Empty : 
                                componentValue, 1);
                    }

                    input.Country = newCountry;
                }

                if (!string.IsNullOrWhiteSpace(oldTemplate?.AddComponent) &&
                    oldTemplate.AddComponent?.IndexOf('=') > -1)
                {
                    var split = oldTemplate.AddComponent.Split('=');
                    if (ValidReplacementComponents.FirstOrDefault(s => s == split[0]) != null)
                    {
                        input[split[0]] = split[1];
                    }
                }
            }

            if (countryCode == "NL" && !string.IsNullOrWhiteSpace(input.State))
            {
                if (input.State.Equals("Curaçao", StringComparison.InvariantCultureIgnoreCase))
                {
                    countryCode = "CW";
                    input.Country = "Curaçao";
                } else if (input.State.Equals("sint maarten", StringComparison.InvariantCultureIgnoreCase))
                {
                    countryCode = "SX";
                    input.Country = "Sint Maarten";
                } else if (input.State.Equals("aruba", StringComparison.InvariantCultureIgnoreCase))
                {
                    countryCode = "AW";
                    input.Country = "Aruba";
                }
            }

            input.CountryCode = countryCode;
            return input;
        }

        internal InternalAddress NormalizeComponentKeys(InternalAddress input)
        {
            var inputKeys = input.Keys.ToList();
            var keysToDelete = new List<string>();
            var camelToSnakeRegex = new Regex("(?<=[a-z0-9])([A-Z])");

            foreach (var originalKey in inputKeys)
            {
                var originalValue = input[originalKey];
                var snaked = camelToSnakeRegex.Replace(originalKey, "_$1").ToLowerInvariant();

                if (KnownComponents.Contains(snaked) && (!input.ContainsKey(snaked) || string.IsNullOrWhiteSpace(input[snaked])))
                {
                    if (originalValue != null) 
                    {
                        input[snaked] = $"{originalValue}";
                        keysToDelete.Add(originalKey);
                    }
                }
            }

            foreach (var key in keysToDelete)
            {
                input[key] = null;
            }

            return input;
        }

        internal InternalAddress ApplyAliases(InternalAddress input)
        {
            var inputKeys = input.Keys.ToList();
            var tailoredAliases = Aliases.ToList();

            if (!SmallDistrictCountries.Contains(input.CountryCode))
            {
                tailoredAliases = tailoredAliases
                    .Where(a => a.Alias != "district")
                    .ToList();
                
                tailoredAliases.Add(AliasMapping.District);
            }

            foreach (var key in inputKeys)
            {
                var alias = tailoredAliases.FirstOrDefault(a => a.Alias == key);
                if (alias != null &&
                    (!input.ContainsKey(alias.Name) || string.IsNullOrWhiteSpace(input[alias.Name])))
                {
                    input[alias.Name] = input[alias.Alias];
                }
            }

            return input;
        }
        
        internal string? GetStateCode(string state, string? countryCode)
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

        internal string? GetCountyCode(string county, string? countryCode)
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

        internal InternalAddress CleanupInput(InternalAddress input, string[][]? replacements = null,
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

                            if (valRegex.IsMatch(input[inputKey]!))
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

        internal Template FindTemplate(InternalAddress input)
        {
            return !string.IsNullOrWhiteSpace(input.CountryCode) && Templates.TryGetValue(input.CountryCode, out var template) ?
                template : 
                Templates["default"];
        }

        internal string ChooseTemplateText(Template template, InternalAddress input)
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