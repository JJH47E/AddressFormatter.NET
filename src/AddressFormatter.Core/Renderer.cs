using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using Stubble.Core;
using Stubble.Core.Builders;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    using Template = global::AddressFormatter.Core.Configuration.Template;

    internal sealed class Renderer
    {
        private const RegexOptions DefaultOptions =
            RegexOptions.Singleline |
            RegexOptions.Compiled;

        private static readonly StubbleVisitorRenderer _stubbleVisitorRenderer = new StubbleBuilder().Build();

        private static readonly Regex FirstSeparatorRegex =
            new Regex(@"\s*\|\|\s*", RegexOptions.Compiled);

        private static readonly ConcurrentDictionary<string, Regex> PostFormatRegexCache =
            new ConcurrentDictionary<string, Regex>(StringComparer.Ordinal);

        private static readonly (Regex, string)[] CleanupReplacementsRegex = new[]
        {
            (new Regex(@"[\},\s]+$", DefaultOptions), ""),
            (new Regex(@"^[,\s]+", DefaultOptions), ""),
            (new Regex(@"^- ", DefaultOptions), ""),
            (new Regex(@",\s*,", DefaultOptions), ", "),
            (new Regex(@"[ \t]+,[ \t]+", DefaultOptions), ", "),
            (new Regex(@"[ \t][ \t]+", DefaultOptions), " "),
            (new Regex(@"[ \t]\n", DefaultOptions), "\n"),
            (new Regex(@"\n,", DefaultOptions), "\n"),
            (new Regex(@",,+", DefaultOptions), ","),
            (new Regex(@",\n", DefaultOptions), "\n"),
            (new Regex(@"\n[ \t]+", DefaultOptions), "\n"),
            (new Regex(@"\n\n+", DefaultOptions), "\n")
        };

        private static string Dedupe(string[] inputChunks, string delimiter)
        {
            var seen = new HashSet<string>(inputChunks.Length, StringComparer.Ordinal);
            var result = new List<string>(inputChunks.Length);

            foreach (var chunk in inputChunks)
            {
                var trimmedChunk = chunk.Trim();

                if (string.Equals(trimmedChunk, "new york", StringComparison.OrdinalIgnoreCase))
                {
                    seen.Add(trimmedChunk);
                    result.Add(trimmedChunk);
                    continue;
                }

                if (seen.Add(trimmedChunk))
                {
                    result.Add(trimmedChunk);
                }
            }

            return string.Join(delimiter, result);
        }

        private static string CleanupRender(string text)
        {
            var modifiedText = text;
            foreach (var replacementRegex in CleanupReplacementsRegex)
            {
                modifiedText = replacementRegex.Item1.Replace(modifiedText, replacementRegex.Item2);
            }

            modifiedText = Dedupe(modifiedText.Split('\n'), "\n");

            return modifiedText.Trim();
        }

        private static Func<string, object> GetFirstHelper(Dictionary<string, object?> objectInput)
        {
            return templateBody =>
            {
                var possibilitiesString = _stubbleVisitorRenderer.Render(templateBody, objectInput);
                var possibilities = FirstSeparatorRegex.Split(possibilitiesString);

                foreach (var possibility in possibilities)
                {
                    if (!string.IsNullOrEmpty(possibility))
                    {
                        return possibility;
                    }
                }

                return string.Empty;
            };
        }

        internal static string Render(Template template, InternalAddress input)
        {
            var templateText = TemplateHelpers.ChooseTemplateText(template, input);
            var templateInput = new Dictionary<string, object?>(input.Count + 1, StringComparer.Ordinal);
            foreach (var kvp in input)
            {
                templateInput[kvp.Key] = kvp.Value;
            }

            templateInput["first"] = GetFirstHelper(templateInput);

            var render = _stubbleVisitorRenderer.Render(templateText, templateInput);
            render = CleanupRender(render);

            if (template.PostFormatReplace != null)
            {
                foreach (var replacement in template.PostFormatReplace)
                {
                    var postFormatRegex = PostFormatRegexCache.GetOrAdd(
                        replacement[0],
                        pattern => new Regex(pattern, RegexOptions.Compiled));
                    render = postFormatRegex.Replace(render, replacement[1]);
                }
            }

            render = CleanupRender(render);

            if (string.IsNullOrWhiteSpace(render))
            {
                var fallbackValues = new List<string>(input.Count);
                foreach (var value in input.Values)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        fallbackValues.Add(value!);
                    }
                }

                render = CleanupRender(string.Join(", ", fallbackValues));
            }

            return render + "\n";
        }
    }
}