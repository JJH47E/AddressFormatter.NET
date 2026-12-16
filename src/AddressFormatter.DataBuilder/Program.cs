using AddressFormatter.DataBuilder;
using AddressFormatter.DataBuilder.Converters;
using AddressFormatter.DataBuilder.Generators;

// Regenerates the static configuration tables in AddressFormatter.Core from the
// address-formatting submodule. Each table is written to `Configuration.<Member>.cs`.

var target = new GenerationTarget(Namespace: "AddressFormatter.Core.Configuration", ClassName: "Configuration");

Generate("Templates", member => CodeGenerator.GenerateTemplates(
    TemplateDataConverter.Convert(ConfigFiles.Read("countries", "worldwide.yaml")), member, target));

Generate("CountryToLang", member => CodeGenerator.GenerateDictionary(
    CountryLangConverter.Convert(ConfigFiles.Read("country2lang.yaml")), member, target));

Generate("StateCodes", member => CodeGenerator.GenerateCodeMappings(
    StateCodesConverter.Convert(ConfigFiles.Read("state_codes.yaml")), member, target));

Generate("CountyCodes", member => CodeGenerator.GenerateCodeMappings(
    StateCodesConverter.Convert(ConfigFiles.Read("county_codes.yaml")), member, target));

Generate("Aliases", member => CodeGenerator.GenerateAliases(
    AliasesConverter.Convert(ConfigFiles.Read("components.yaml")), member, target));

Generate("CountryNames", member => CodeGenerator.GenerateDictionary(
    CountryCodeConverter.Convert(ConfigFiles.Read("country_codes.yaml")), member, target));

Generate("Abbreviations", member => CodeGenerator.GenerateAbbreviations(
    AbbreviationsConverter.Convert(ConfigFiles.ReadAll("abbreviations")), member, target));

void Generate(string memberName, Func<string, string> generate) =>
    ConfigFiles.Write($"{target.ClassName}.{memberName}.cs", generate(memberName));
