using AddressFormatter.DataBuilder;
using AddressFormatter.DataBuilder.Converters;

var generalConverter = new GeneralDataConverter();

// Process `countries/worldwide.yaml`
var worldwideYamlString = FileLoader.LoadConfigurationYaml("countries", "worldwide.yaml");
var worldwideJsonString = generalConverter.ExtractData(worldwideYamlString);
FileLoader.SaveConfigurationJson(worldwideJsonString, "templates.json");

// Process `country2lang.yaml`
var countryLangConverter = new CountryLangConverter();
var countryToLangYamlString = FileLoader.LoadConfigurationYaml("country2lang.yaml");
var countryToLangJsonString = countryLangConverter.ExtractData(countryToLangYamlString);
FileLoader.SaveConfigurationJson(countryToLangJsonString, "country-to-lang.json");

// Process `state_codes.yaml`
var stateCodesConverter = new StateCodesConverter();
var stateCodesYamlString = FileLoader.LoadConfigurationYaml("state_codes.yaml");
var stateCodesJsonString = stateCodesConverter.ExtractData(stateCodesYamlString);
FileLoader.SaveConfigurationJson(stateCodesJsonString, "state-codes.json");

// Process `county_codes.yaml`
var countyCodesYamlString = FileLoader.LoadConfigurationYaml("county_codes.yaml");
var countyCodesJsonString = stateCodesConverter.ExtractData(countyCodesYamlString);
FileLoader.SaveConfigurationJson(countyCodesJsonString, "county-codes.json");

// Process `components.yaml`
var aliasesConverter = new AliasesConverter();
var componentsYamlString = FileLoader.LoadConfigurationYaml("components.yaml");
var aliasesJsonString = aliasesConverter.ExtractData(componentsYamlString);
FileLoader.SaveConfigurationJson(aliasesJsonString, "aliases.json");

// Process `country_codes.yaml`
var countryCodeConverter = new CountryCodeConverter();
var countryCodesYamlString = FileLoader.LoadConfigurationYaml("country_codes.yaml");
var countryCodesJsonString = countryCodeConverter.ExtractData(countryCodesYamlString);
FileLoader.SaveConfigurationJson(countryCodesJsonString, "country-names.json");

// Process `abbreviations/`
var abbreviationFiles = FileLoader.LoadManyConfigurationYaml("abbreviations");
var abbreviationsConverter = new AbbreviationsConverter();
var abbreviationsJsonString = abbreviationsConverter.ExtractData(abbreviationFiles);
FileLoader.SaveConfigurationJson(abbreviationsJsonString, "abbreviations.json");