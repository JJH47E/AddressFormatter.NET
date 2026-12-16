using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using static AddressFormatter.Core.Configuration.Configuration;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    internal static class AddressCleaner
    {
        private static readonly Regex WashingtonRegex =
            new Regex(@"^washington,? d\.?c\.?$", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex MultiCodeRegex =
            new Regex(@"^(\d{5}),\d{5}", RegexOptions.Compiled);

        private static readonly Regex PostcodeRangeRegex =
            new Regex(@"\d+;\d+", RegexOptions.Compiled);

        private static readonly ConcurrentDictionary<string, Regex> DynamicRegexCache =
            new ConcurrentDictionary<string, Regex>(StringComparer.Ordinal);

        private static readonly Dictionary<string, Dictionary<string, string>> StateCodeLookup = BuildStateCodeLookup();

        private static Dictionary<string, Dictionary<string, string>> BuildStateCodeLookup()
        {
            var result = new Dictionary<string, Dictionary<string, string>>(StateCodes.Count, StringComparer.Ordinal);
            foreach (var kvp in StateCodes)
            {
                var countryLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var mapping in kvp.Value)
                {
                    if (mapping.Name != null && !countryLookup.ContainsKey(mapping.Name))
                    {
                        countryLookup[mapping.Name] = mapping.Key;
                    }

                    if (mapping.Names != null)
                    {
                        foreach (var name in mapping.Names.Values)
                        {
                            if (!countryLookup.ContainsKey(name))
                            {
                                countryLookup[name] = mapping.Key;
                            }
                        }
                    }
                }

                result[kvp.Key] = countryLookup;
            }

            return result;
        }

        private static Regex GetCachedRegex(string pattern) =>
            DynamicRegexCache.GetOrAdd(pattern, p => new Regex(p, RegexOptions.Compiled));

        /// <summary>
        /// A template "replace" rule, parsed once. Rules are either "component=regex" (only applied
        /// to that component) or a bare regex (applied to every component).
        /// </summary>
        private sealed class ParsedReplacement
        {
            public ParsedReplacement(string[] replacement)
            {
                Pattern = replacement[0];
                Replacement = replacement[1];
                PrefixLength = Pattern.IndexOf('=');
                FullRegex = new Lazy<Regex>(() => GetCachedRegex(Pattern));
                ValueRegex = PrefixLength < 0
                    ? FullRegex
                    : new Lazy<Regex>(() => GetCachedRegex(Pattern.Substring(PrefixLength + 1)));
            }

            public string Pattern { get; }
            public string Replacement { get; }
            public int PrefixLength { get; }
            public Lazy<Regex> FullRegex { get; }
            public Lazy<Regex> ValueRegex { get; }

            public Regex GetRegexFor(string inputKey)
            {
                if (Pattern.Length > inputKey.Length &&
                    Pattern[inputKey.Length] == '=' &&
                    Pattern.StartsWith(inputKey, StringComparison.OrdinalIgnoreCase))
                {
                    // inputKey is normally the text before the first '='; anything else is a key
                    // containing '=' itself, which gets an uncommon-path lookup.
                    return inputKey.Length == PrefixLength
                        ? ValueRegex.Value
                        : GetCachedRegex(Pattern.Substring(inputKey.Length + 1));
                }

                return FullRegex.Value;
            }
        }

        private static readonly ConditionalWeakTable<string[][], ParsedReplacement[]> ParsedReplacementsCache =
            new ConditionalWeakTable<string[][], ParsedReplacement[]>();

        private static ParsedReplacement[] GetParsedReplacements(string[][] replacements) =>
            ParsedReplacementsCache.GetValue(replacements, r =>
            {
                var parsed = new ParsedReplacement[r.Length];
                for (var i = 0; i < r.Length; i++)
                {
                    parsed[i] = new ParsedReplacement(r[i]);
                }

                return parsed;
            });

        private static readonly ConditionalWeakTable<ComponentReplacement, Tuple<Regex, string>> AbbreviationCache =
            new ConditionalWeakTable<ComponentReplacement, Tuple<Regex, string>>();

        private static Tuple<Regex, string> GetAbbreviation(ComponentReplacement replacement) =>
            AbbreviationCache.GetValue(replacement, r => Tuple.Create(
                GetCachedRegex($@"(^|\s){r.Src}\b"),
                "${1}" + r.Dest));

        internal static string? GetStateCode(string state, string? countryCode)
        {
            if (countryCode is null || !StateCodeLookup.TryGetValue(countryCode, out var stateLookup))
            {
                return null;
            }

            return stateLookup.TryGetValue(state, out var code) ? code : null;
        }

        internal static string? GetCountyCode(string county, string? countryCode)
        {
            if (countryCode is null || !CountyCodes.TryGetValue(countryCode, out var countyCodes))
            {
                return null;
            }

            foreach (var mapping in countyCodes)
            {
                if (mapping.Name != null && string.Equals(mapping.Name, county, StringComparison.OrdinalIgnoreCase))
                {
                    return mapping.Key;
                }

                if (mapping.Names != null)
                {
                    foreach (var name in mapping.Names.Values)
                    {
                        // e.g. "Città metropolitana di Firenze" contains the known name "Firenze"
                        if (county.IndexOf(name, StringComparison.OrdinalIgnoreCase) > -1)
                        {
                            return mapping.Key;
                        }
                    }
                }
            }

            return null;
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

            if (replacements != null && replacements.Length > 0)
            {
                var parsedReplacements = GetParsedReplacements(replacements);
                foreach (var inputKey in input.Keys)
                {
                    var currentValue = input[inputKey];
                    if (string.IsNullOrWhiteSpace(currentValue))
                    {
                        continue;
                    }

                    foreach (var replacement in parsedReplacements)
                    {
                        currentValue = replacement.GetRegexFor(inputKey).Replace(currentValue, replacement.Replacement);
                    }

                    input[inputKey] = currentValue;
                }
            }

            if (string.IsNullOrWhiteSpace(input.StateCode) && !string.IsNullOrWhiteSpace(input.State))
            {
                input.StateCode = GetStateCode(input.State, input.CountryCode);

                if (WashingtonRegex.IsMatch(input.State))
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

            List<string>? unknownValues = null;
            foreach (var kvp in input)
            {
                if (!string.IsNullOrWhiteSpace(kvp.Value) && !KnownComponents.Contains(kvp.Key))
                {
                    unknownValues ??= new List<string>();
                    unknownValues.Add(kvp.Value!);
                }
            }

            if (unknownValues != null)
            {
                input.Attention = string.Join(", ", unknownValues);
            }

            if (!string.IsNullOrWhiteSpace(input.Postcode) && (options?.CleanupPostcode ?? true))
            {
                if (input.Postcode.Length > 20)
                {
                    input.Postcode = null;
                }
                else if (PostcodeRangeRegex.IsMatch(input.Postcode))
                {
                    // OSM may use postcode ranges
                    input.Postcode = null;
                }
                else
                {
                    var multiCodeMatch = MultiCodeRegex.Match(input.Postcode);
                    if (multiCodeMatch.Success)
                    {
                        input.Postcode = multiCodeMatch.Groups[1].Value;
                    }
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
                            if (string.IsNullOrWhiteSpace(abbreviation.Component) ||
                                !input.TryGetValue(abbreviation.Component, out var componentValue) ||
                                string.IsNullOrWhiteSpace(componentValue))
                            {
                                continue;
                            }

                            foreach (var replacement in abbreviation.Replacements)
                            {
                                var (regex, substitution) = GetAbbreviation(replacement);
                                componentValue = regex.Replace(componentValue, substitution);
                            }

                            input[abbreviation.Component] = componentValue;
                        }
                    }
                }
            }

            // naive url cleanup, keys might have changed along the cleanup
            foreach (var inputKey in input.Keys)
            {
                var value = input[inputKey];
                if (!string.IsNullOrWhiteSpace(value) &&
                    (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                     value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
                {
                    input[inputKey] = null;
                }
            }

            return input;
        }
    }
}