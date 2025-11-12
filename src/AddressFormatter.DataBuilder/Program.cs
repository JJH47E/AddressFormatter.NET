using System.Text.Json;
using AddressFormatter.DataBuilder;
using AddressFormatter.DataBuilder.Converters;
using AddressFormatter.DataBuilder.Generators;

// Process `countries/worldwide.yaml`
var generalConverter = new TemplateDataConverter();
var worldwideYamlString = FileLoader.LoadConfigurationYaml("countries", "worldwide.yaml");
var worldwideJsonString = generalConverter.ExtractData(worldwideYamlString);
//FileLoader.SaveConfigurationJson(worldwideJsonString, "templates.json");
FileLoader.SaveConfigurationFile(
    CodeGenerator.GeneratePartialStaticTemplateObjectFileContent(
        JsonSerializer.Deserialize<Dictionary<string, TemplateDataConverter.Template>>(worldwideJsonString)!, "Templates", "Configuration",
        "AddressFormatter.Core.Configuration"),
    "Configuration.Templates.cs");

// Process `country2lang.yaml`
var countryLangConverter = new CountryLangConverter();
var countryToLangYamlString = FileLoader.LoadConfigurationYaml("country2lang.yaml");
var countryToLangJsonString = countryLangConverter.ExtractData(countryToLangYamlString);
//FileLoader.SaveConfigurationJson(countryToLangJsonString, "country-to-lang.json");
FileLoader.SaveConfigurationFile(
    CodeGenerator.GenerateStaticClassFileContent(
        JsonSerializer.Deserialize<Dictionary<string, string[]>>(countryToLangJsonString)!, "CountryToLang", "Configuration",
        "AddressFormatter.Core.Configuration"),
    "Configuration.CountryToLang.cs");

// Process `state_codes.yaml`
var stateCodesConverter = new StateCodesConverter();
var stateCodesYamlString = FileLoader.LoadConfigurationYaml("state_codes.yaml");
var stateCodesDict = stateCodesConverter.ExtractData(stateCodesYamlString);
//FileLoader.SaveConfigurationJson(stateCodesJsonString, "state-codes.json");
FileLoader.SaveConfigurationFile(
    CodeGenerator.GenerateStateCodeFileContent(
        stateCodesDict,
        "StateCodes",
        "Configuration", 
        "AddressFormatter.Core.Configuration"),
    "Configuration.StateCodes.cs");

// Process `county_codes.yaml`
var countyCodesYamlString = FileLoader.LoadConfigurationYaml("county_codes.yaml");
var countyCodesDict = stateCodesConverter.ExtractData(countyCodesYamlString);
//FileLoader.SaveConfigurationJson(countyCodesJsonString, "county-codes.json");
FileLoader.SaveConfigurationFile(
    CodeGenerator.GenerateStateCodeFileContent(
        countyCodesDict,
        "CountyCodes",
        "Configuration", 
        "AddressFormatter.Core.Configuration"),
    "Configuration.CountyCodes.cs");

// Process `components.yaml`
var aliasesConverter = new AliasesConverter();
var componentsYamlString = FileLoader.LoadConfigurationYaml("components.yaml");
var aliasMappingsJson = aliasesConverter.ExtractData(componentsYamlString);
// save json file for regression checks
FileLoader.SaveConfigurationFile(
    CodeGenerator.GenerateAliasConfigurationFileContent(
        JsonSerializer.Deserialize<List<AliasMapping>>(aliasMappingsJson)!,
        "Aliases",
        "Configuration",
        "AddressFormatter.Core.Configuration"),
    "Configuration.Aliases.cs");

// Process `country_codes.yaml`
var countryCodeConverter = new CountryCodeConverter();
var countryCodesYamlString = FileLoader.LoadConfigurationYaml("country_codes.yaml");
var countryCodesJson = countryCodeConverter.ExtractData(countryCodesYamlString);
// save json file for regression checks
FileLoader.SaveConfigurationFile(
    CodeGenerator.GenerateStaticClassFileContent(
        JsonSerializer.Deserialize<Dictionary<string, string>>(countryCodesJson)!, "CountryNames", "Configuration",
        "AddressFormatter.Core.Configuration"),
    "Configuration.CountryNames.cs");

// Process `abbreviations/`
var abbreviationFiles = FileLoader.LoadManyConfigurationYaml("abbreviations");
var abbreviationsConverter = new AbbreviationsConverter();
var abbreviationsJsonString = abbreviationsConverter.ExtractData(abbreviationFiles);
//FileLoader.SaveConfigurationJson(abbreviationsJsonString, "abbreviations.json");
// save json file for refression checks
FileLoader.SaveConfigurationFile(
    CodeGenerator.GeneratePartialStaticDictionaryFileContent(
        JsonSerializer.Deserialize<Dictionary<string, ComponentReplacements[]>>(abbreviationsJsonString)!,
        "Abbreviations",
        "Configuration",
        "AddressFormatter.Core.Configuration"),
    "Configuration.Abbreviations.cs");