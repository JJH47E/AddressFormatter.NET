using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    internal static class AddressHelpers
    {
        private static readonly Regex ComponentRegex =
            new Regex(@"\$(\w*)", RegexOptions.Compiled);

        private static readonly Regex CamelToSnakeRegex =
            new Regex("(?<=[a-z0-9])([A-Z])", RegexOptions.Compiled);

        private static readonly HashSet<string> SmallDistrictCountries = new HashSet<string>(StringComparer.Ordinal)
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

        private static readonly Dictionary<string, string> AliasLookup = BuildAliasLookup();

        private static Dictionary<string, string> BuildAliasLookup()
        {
            var lookup = new Dictionary<string, string>(Aliases.Count, StringComparer.Ordinal);
            foreach (var mapping in Aliases)
            {
                if (!lookup.ContainsKey(mapping.Alias))
                {
                    lookup[mapping.Alias] = mapping.Name;
                }
            }

            return lookup;
        }

        internal static InternalAddress DetermineCountryCode(InternalAddress input, string? fallbackCountryCode = null)
        {
            var countryCode = input.CountryCode?.ToUpperInvariant();

            if ((string.IsNullOrWhiteSpace(countryCode) || !Templates.ContainsKey(countryCode)) && !string.IsNullOrWhiteSpace(fallbackCountryCode))
            {
                countryCode = fallbackCountryCode.ToUpperInvariant();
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
                countryCode = template.UseCountry.ToUpperInvariant();

                if (!string.IsNullOrWhiteSpace(template.ChangeCountry))
                {
                    var newCountry = template.ChangeCountry;
                    var componentMatch = ComponentRegex.Match(newCountry);

                    if (componentMatch.Success)
                    {
                        var componentKey = componentMatch.Groups[1].Value;
                        var componentValue = input.GetValueOrDefault(componentKey);

                        newCountry = ComponentRegex.Replace(newCountry,
                            string.IsNullOrWhiteSpace(componentValue) ?
                                string.Empty :
                                componentValue, 1);
                    }

                    input.Country = newCountry;
                }

                if (!string.IsNullOrWhiteSpace(template.AddComponent) &&
                    template.AddComponent.StartsWith("state=", StringComparison.Ordinal))
                {
                    var eqIndex = template.AddComponent.IndexOf('=');
                    var nextEqIndex = template.AddComponent.IndexOf('=', eqIndex + 1);
                    input["state"] = nextEqIndex > -1
                        ? template.AddComponent.Substring(eqIndex + 1, nextEqIndex - eqIndex - 1)
                        : template.AddComponent.Substring(eqIndex + 1);
                }
            }

            if (countryCode == "NL" && !string.IsNullOrWhiteSpace(input.State))
            {
                if (input.State.Equals("Curaçao", StringComparison.InvariantCultureIgnoreCase))
                {
                    countryCode = "CW";
                    input.Country = "Curaçao";
                }
                else if (input.State.Equals("sint maarten", StringComparison.InvariantCultureIgnoreCase))
                {
                    countryCode = "SX";
                    input.Country = "Sint Maarten";
                }
                else if (input.State.Equals("aruba", StringComparison.InvariantCultureIgnoreCase))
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
            var inputKeys = new string[input.Count];
            input.Keys.CopyTo(inputKeys, 0);
            List<string>? keysToDelete = null;

            foreach (var originalKey in inputKeys)
            {
                var originalValue = input[originalKey];
                var snaked = CamelToSnakeRegex.Replace(originalKey, "_$1").ToLowerInvariant();

                if (KnownComponents.Contains(snaked) &&
                    (!input.TryGetValue(snaked, out var existingValue) || string.IsNullOrWhiteSpace(existingValue)))
                {
                    if (originalValue != null)
                    {
                        input[snaked] = originalValue;
                        keysToDelete ??= new List<string>();
                        keysToDelete.Add(originalKey);
                    }
                }
            }

            if (keysToDelete != null)
            {
                foreach (var key in keysToDelete)
                {
                    input[key] = null;
                }
            }

            return input;
        }

        internal static InternalAddress ApplyAliases(InternalAddress input)
        {
            var inputKeys = new string[input.Count];
            input.Keys.CopyTo(inputKeys, 0);
            var isSmallDistrict = input.CountryCode != null && SmallDistrictCountries.Contains(input.CountryCode);

            foreach (var key in inputKeys)
            {
                string? targetName;
                if (!isSmallDistrict && key == "district")
                {
                    targetName = "state_district";
                }
                else if (!AliasLookup.TryGetValue(key, out targetName))
                {
                    continue;
                }

                if (!input.TryGetValue(targetName, out var existingValue) || string.IsNullOrWhiteSpace(existingValue))
                {
                    input[targetName] = input[key];
                }
            }

            return input;
        }
    }
}