using System.Text;
using AddressFormatter.DataBuilder.Models;

namespace AddressFormatter.DataBuilder.Generators;

/// <summary>The namespace and (partial) class that generated members are emitted into.</summary>
internal sealed record GenerationTarget(string Namespace, string ClassName);

/// <summary>
/// Emits C# source for the static configuration tables consumed by <c>AddressFormatter.Core</c>.
/// </summary>
internal static class CodeGenerator
{
    public static string GenerateDictionary<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> data, string memberName, GenerationTarget target)
        where TKey : notnull
    {
        var keyType = CSharpTypeName<TKey>();
        var valueType = CSharpTypeName<TValue>();

        return GenerateFile(target, ["System.Collections.Generic"], sb =>
        {
            sb.AppendLine("        /// <summary>");
            sb.AppendLine("        /// The key-value pairs are stored in a static, read-only dictionary.");
            sb.AppendLine("        /// </summary>");
            sb.AppendLine($"        public static readonly IReadOnlyDictionary<{keyType}, {valueType}> {memberName} = ");
            sb.AppendLine($"            new Dictionary<{keyType}, {valueType}>");
            sb.AppendLine("            {");

            foreach (var (key, value) in data)
            {
                sb.AppendLine($"                {{ {Literal(key)}, {Literal(value)} }},");
            }

            sb.AppendLine("            };");
        }, classSummary: "Provides static, compile-time access to configuration settings.");
    }

    public static string GenerateAliases(IEnumerable<AliasMapping> data, string memberName, GenerationTarget target) =>
        GenerateFile(target, ["System.Collections.Generic"], sb =>
        {
            sb.AppendLine("        /// <summary>");
            sb.AppendLine("        /// Provides a static, read-only list of all alias mappings.");
            sb.AppendLine("        /// </summary>");
            sb.AppendLine($"        public static readonly IReadOnlyList<AliasMapping> {memberName} = new List<AliasMapping>");
            sb.AppendLine("        {");

            foreach (var (alias, name) in data)
            {
                sb.AppendLine("            new AliasMapping");
                sb.AppendLine("            {");
                sb.AppendLine($"                Alias = {Literal(alias)},");
                sb.AppendLine($"                Name = {Literal(name)},");
                sb.AppendLine("            },");
            }

            sb.AppendLine("        };");
        });

    public static string GenerateTemplates(
        IReadOnlyDictionary<string, Template> data, string memberName, GenerationTarget target) =>
        GenerateFile(target, ["System.Collections.Generic", "System.Linq"], sb =>
        {
            sb.AppendLine("        /// <summary>");
            sb.AppendLine("        /// Static, read-only dictionary containing address template mappings.");
            sb.AppendLine("        /// Key is the country code, Value is the Template object.");
            sb.AppendLine("        /// </summary>");
            sb.AppendLine($"        public static readonly IReadOnlyDictionary<string, Template> {memberName} = ");
            sb.AppendLine("            new Dictionary<string, Template>");
            sb.AppendLine("            {");

            foreach (var (countryCode, template) in data)
            {
                sb.AppendLine($"                {{ {Literal(countryCode)}, new Template");
                sb.AppendLine("                    {");
                sb.AppendLine($"                        AddressTemplate = {Literal(template.AddressTemplate)},");
                sb.AppendLine($"                        FallbackTemplate = {Literal(template.FallbackTemplate)},");
                sb.AppendLine($"                        UseCountry = {Literal(template.UseCountry)},");
                sb.AppendLine($"                        ChangeCountry = {Literal(template.ChangeCountry)},");
                sb.AppendLine($"                        AddComponent = {Literal(template.AddComponent)},");
                AppendJaggedArrayProperty(sb, "Replace", template.Replace);
                AppendJaggedArrayProperty(sb, "PostFormatReplace", template.PostFormatReplace);
                sb.AppendLine("                    }");
                sb.AppendLine("                },");
            }

            sb.AppendLine("            };");
        });

    public static string GenerateAbbreviations(
        IReadOnlyDictionary<string, ComponentReplacements[]> data, string memberName, GenerationTarget target) =>
        GenerateFile(target, ["System.Collections.Generic"], sb =>
        {
            sb.AppendLine("        /// <summary>");
            sb.AppendLine("        /// Static, read-only dictionary of all country abbreviation mappings.");
            sb.AppendLine("        /// The key is the country code (uppercase), and the value is an array of ComponentReplacements.");
            sb.AppendLine("        /// </summary>");
            sb.AppendLine($"        public static readonly IReadOnlyDictionary<string, ComponentReplacements[]> {memberName} = ");
            sb.AppendLine("            new Dictionary<string, ComponentReplacements[]>");
            sb.AppendLine("            {");

            foreach (var (countryCode, components) in data)
            {
                sb.AppendLine($"                {{ {Literal(countryCode)}, new ComponentReplacements[]");
                sb.AppendLine("                    {");

                foreach (var (component, replacements) in components)
                {
                    sb.AppendLine("                        new ComponentReplacements");
                    sb.AppendLine("                        {");
                    sb.AppendLine($"                            Component = {Literal(component)},");
                    sb.AppendLine("                            Replacements = new ComponentReplacement[]");
                    sb.AppendLine("                            {");

                    foreach (var (src, dest) in replacements)
                    {
                        sb.AppendLine("                                new ComponentReplacement");
                        sb.AppendLine("                                {");
                        sb.AppendLine($"                                    Src = {Literal(src)},");
                        sb.AppendLine($"                                    Dest = {Literal(dest)},");
                        sb.AppendLine("                                },");
                    }

                    sb.AppendLine("                            }");
                    sb.AppendLine("                        },");
                }

                sb.AppendLine("                    }");
                sb.AppendLine("                },");
            }

            sb.AppendLine("            };");
        });

    public static string GenerateCodeMappings(
        IReadOnlyDictionary<string, CodeMapping[]> data, string memberName, GenerationTarget target) =>
        GenerateFile(target, ["System.Collections.Generic"], sb =>
        {
            sb.AppendLine("        /// <summary>");
            sb.AppendLine("        /// Static, read-only dictionary containing country-to-state/province code mappings.");
            sb.AppendLine("        /// Key is the country code, Value is an array of CodeMapping objects.");
            sb.AppendLine("        /// </summary>");
            sb.AppendLine($"        public static readonly IReadOnlyDictionary<string, CodeMapping[]> {memberName} = ");
            sb.AppendLine("            new Dictionary<string, CodeMapping[]>");
            sb.AppendLine("            {");

            foreach (var (countryCode, mappings) in data)
            {
                sb.AppendLine($"                {{ {Literal(countryCode)}, new CodeMapping[]");
                sb.AppendLine("                    {");

                foreach (var (key, name, names) in mappings)
                {
                    sb.AppendLine("                        new CodeMapping");
                    sb.AppendLine("                        {");
                    sb.AppendLine($"                            Key = {Literal(key)},");

                    if (names is { Count: > 0 })
                    {
                        sb.AppendLine("                            Name = null,");
                        sb.AppendLine("                            Names = new Dictionary<string, string>");
                        sb.AppendLine("                            {");

                        foreach (var (language, localName) in names)
                        {
                            sb.AppendLine($"                                {{ {Literal(language)}, {Literal(localName)} }},");
                        }

                        sb.AppendLine("                            },");
                    }
                    else
                    {
                        sb.AppendLine($"                            Name = {Literal(name)},");
                        sb.AppendLine("                            Names = null,");
                    }

                    sb.AppendLine("                        },");
                }

                sb.AppendLine("                    }");
                sb.AppendLine("                },");
            }

            sb.AppendLine("            };");
        });

    /// <summary>
    /// Writes the shared file scaffolding (header comment, usings, namespace and partial class) around
    /// the members emitted by <paramref name="writeMembers"/>.
    /// </summary>
    private static string GenerateFile(
        GenerationTarget target,
        string[] usings,
        Action<StringBuilder> writeMembers,
        string? classSummary = null)
    {
        var sb = new StringBuilder();

        sb.AppendLine("// This file was automatically generated by the CodeGenerator");
        foreach (var ns in usings)
        {
            sb.AppendLine($"using {ns};");
        }

        sb.AppendLine();
        sb.AppendLine($"namespace {target.Namespace}");
        sb.AppendLine("{");

        if (classSummary is not null)
        {
            sb.AppendLine("    /// <summary>");
            sb.AppendLine($"    /// {classSummary}");
            sb.AppendLine("    /// </summary>");
        }

        sb.AppendLine($"    internal static partial class {target.ClassName}");
        sb.AppendLine("    {");
        writeMembers(sb);
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    /// <summary>Emits a <c>string[][]</c> property initializer; empty arrays are emitted as <c>null</c>.</summary>
    private static void AppendJaggedArrayProperty(StringBuilder sb, string propertyName, string[][]? rows)
    {
        if (rows is null or [])
        {
            sb.AppendLine($"                        {propertyName} = null,");
            return;
        }

        sb.AppendLine($"                        {propertyName} = new string[][]");
        sb.AppendLine("                        {");

        foreach (var row in rows)
        {
            sb.AppendLine($"                            new string[] {{ {string.Join(", ", row.Select(Literal))} }},");
        }

        sb.AppendLine("                        },");
    }

    private static string CSharpTypeName<T>() => typeof(T) switch
    {
        var t when t == typeof(string) => "string",
        var t when t == typeof(string[]) => "string[]",
        var t when t == typeof(int) => "int",
        var t => t.Name,
    };

    private static string Literal(object? value) => value switch
    {
        null => "null",
        string s => Literal(s),
        string[] [] => "System.Array.Empty<string>()",
        string[] items => $"new[] {{{string.Join(",", items.Select(Literal))}}}",
        bool b => b ? "true" : "false",
        _ => value.ToString() ?? "null",
    };

    private static string Literal(string? value) => value is null
        ? "null"
        : $"\"{value.Replace("\\", @"\\").Replace("\"", "\\\"").Replace("\r", @"\r").Replace("\n", @"\n")}\"";
}
