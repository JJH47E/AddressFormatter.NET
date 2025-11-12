using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AddressFormatter.Core.Configuration;
using Nustache.Core;

[assembly: InternalsVisibleTo("AddressFormatter.UnitTests")]
namespace AddressFormatter.Core
{
    using Template = global::AddressFormatter.Core.Configuration.Template;

    internal class Renderer
    {
        private const RegexOptions DefaultOptions = 
            RegexOptions.Singleline | 
            RegexOptions.Compiled;
        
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

        private static  string Dedupe(string[] inputChunks, string delimiter, Action<string>? modifier = null)
        {
            var seen = new Dictionary<string, int>();
            var result = new List<string>();

            foreach (var chunk in inputChunks)
            {
                var trimmedChunk = chunk.Trim();

                if (trimmedChunk.ToLower() == "new york")
                {
                    seen[trimmedChunk] = 1;
                    result.Add(trimmedChunk);
                    continue;
                }

                if (!seen.ContainsKey(trimmedChunk))
                {
                    seen[trimmedChunk] = 1;

                    var copy = $"{trimmedChunk}";
                    modifier?.Invoke(copy);
                    result.Add(copy);
                }
            }

            return string.Join(delimiter, result);
        }

        private static string CleanupRender(string text)
        {
            var modifiedText = $"{text}";
            foreach (var replacementRegex in CleanupReplacementsRegex)
            {
                modifiedText = replacementRegex.Item1.Replace(modifiedText, replacementRegex.Item2);
                modifiedText = Dedupe(modifiedText.Split('\n'), "\n", s =>
                {
                    Dedupe(s.Split(", "), ", ");
                });
            }

            return modifiedText.Trim();
        }
        
        private static Lambda<string, object> GetFirstHelper(Dictionary<string, string?> input)
        {
            var objectInput = input.ToDictionary(kvp => kvp.Key, kvp => (object?)kvp.Value);

            return templateBody =>
            {
                var possibilitiesString = Nustache.Core.Render.StringToString(templateBody, objectInput);
            
                var possibilities = Regex.Split(possibilitiesString, @"\s*\|\|\s*");

                return possibilities
                    .FirstOrDefault(b => !string.IsNullOrEmpty(b)) ?? string.Empty;
            };
        }

        internal static string Render(Template template, InternalAddress input)
        {
            var templateText = TemplateHelpers.ChooseTemplateText(template, input);
            var templateInput = input.ToDictionary(kvp => kvp.Key, kvp => (object?)kvp.Value);
            templateInput["first"] = GetFirstHelper(input); 
            
            var render = Nustache.Core.Render.StringToString(templateText, templateInput);
            render = CleanupRender(render);

            if (template.PostFormatReplace != null)
            {
                foreach (var replacement in template.PostFormatReplace)
                {
                    render = Regex.Replace(render, replacement[0], replacement[1]);
                }
            }
        
            render = CleanupRender(render);

            if (string.IsNullOrWhiteSpace(render))
            {
                render = CleanupRender(
                    string.Join(", ", 
                        input.Values
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                    )
                );
            }

            return render + "\n";
        }
    }
}