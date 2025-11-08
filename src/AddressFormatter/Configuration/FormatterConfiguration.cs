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
            var assemblyPath = Assembly.GetAssembly(typeof(FormatterConfiguration)).Location;
            var assemblyDirectory = Path.GetDirectoryName(assemblyPath);

            if (string.IsNullOrWhiteSpace(assemblyDirectory))
            {
                throw new InvalidOperationException("Cannot determine the directory of the executing assembly.");
            }

            var parentDirectory = Path.GetFullPath(Path.Combine(assemblyDirectory, "Assets"));
            
            var templatesJson = File.ReadAllText(Path.Combine(parentDirectory, "templates.json"));
            _templates = JsonSerializer.Deserialize<Dictionary<string, Template>>(templatesJson);
        }
    }
}