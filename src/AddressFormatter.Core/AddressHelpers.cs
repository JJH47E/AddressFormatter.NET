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
    internal static class AddressHelpers
    {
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
        
        internal static InternalAddress DetermineCountryCode(InternalAddress input, string? fallbackCountryCode = null)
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

        internal static InternalAddress NormalizeComponentKeys(InternalAddress input)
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

        internal static InternalAddress ApplyAliases(InternalAddress input)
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
    }
}