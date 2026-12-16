using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using Stubble.Core;
using Stubble.Core.Builders;
using Stubble.Core.Parser;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    using Template = global::AddressFormatter.Core.Configuration.Template;

    internal sealed class Renderer
    {
        private const RegexOptions DefaultOptions =
            RegexOptions.Singleline |
            RegexOptions.Compiled;

        // Stubble's default parsed-template cache only holds 15 entries. Every country template and
        // every {{#first}} section body is a separate entry, so a multi-country workload would
        // re-parse templates constantly. Size it to comfortably hold every bundled template.
        private const uint TemplateCacheSize = 4096;

        private static readonly StubbleVisitorRenderer _stubbleVisitorRenderer = new StubbleBuilder()
            .Configure(settings => settings.SetMustacheParser(new CachedMustacheParser(TemplateCacheSize)))
            .Build();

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

        private static bool IsNewYork(string chunk) =>
            string.Equals(chunk, "new york", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Removes repeated ", "-separated chunks from a single line.
        /// </summary>
        private static string DedupeChunks(string line)
        {
            if (line.IndexOf(", ", StringComparison.Ordinal) < 0)
            {
                return line;
            }

            var chunks = line.Split(", ");
            var seen = new HashSet<string>(chunks.Length, StringComparer.Ordinal);
            var result = new List<string>(chunks.Length);

            foreach (var chunk in chunks)
            {
                var trimmedChunk = chunk.Trim();

                // "New York" is never deduped (e.g. "New York, New York")
                if (IsNewYork(trimmedChunk))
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

            return string.Join(", ", result);
        }

        /// <summary>
        /// Removes repeated lines, and repeated ", "-separated chunks within each line.
        /// </summary>
        private static string Dedupe(string text)
        {
            var lines = text.Split('\n');
            var seen = new HashSet<string>(lines.Length, StringComparer.Ordinal);
            var result = new StringBuilder(text.Length);
            var isFirstLine = true;

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                string? toAppend = null;

                if (IsNewYork(trimmedLine))
                {
                    seen.Add(trimmedLine);
                    toAppend = trimmedLine;
                }
                else if (seen.Add(trimmedLine))
                {
                    toAppend = DedupeChunks(trimmedLine);
                }

                if (toAppend != null)
                {
                    if (!isFirstLine)
                    {
                        result.Append('\n');
                    }

                    result.Append(toAppend);
                    isFirstLine = false;
                }
            }

            return result.ToString();
        }

        private static string CleanupRender(string text)
        {
            var modifiedText = text;
            foreach (var (regex, replacement) in CleanupReplacementsRegex)
            {
                modifiedText = regex.Replace(modifiedText, replacement);
            }

            return Dedupe(modifiedText).Trim();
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