using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace AddressFormatter.Configuration
{
    public static class FormatterConfiguration
    {
        private static Dictionary<string, Template>? _templates;

        public static Dictionary<string, Template> Templates => _templates ?? throw new InvalidOperationException("Templates not loaded, ensure LoadConfiguration() has been called");

        public static void LoadConfiguration()
        {
            // TODO: Tidy this up
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream("AddressFormatter.Assets.templates.json"))
            {
                using (var streamReader = new StreamReader(stream))
                {
                    var json = streamReader.ReadToEnd();
                    _templates = JsonSerializer.Deserialize<Dictionary<string, Template>>(json);
                }
            }
        }
    }
}