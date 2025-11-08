using AddressFormatter.DataBuilder;
using AddressFormatter.DataBuilder.Converters;

// Process `county_codes.yaml`
var countryCodeConverter = new CountryCodeConverter();
var countryCodesYamlString = FileLoader.LoadConfigurationYaml("country_codes.yaml");
var countryCodesJsonString = countryCodeConverter.ExtractData(countryCodesYamlString);
FileLoader.SaveConfigurationJson(countryCodesJsonString, "country-names.json");

// Process `abbreviations/`
var abbreviationFiles = FileLoader.LoadManyConfigurationYaml("abbreviations");
var abbreviationsConverter = new AbbreviationsConverter();
var abbreviationsJsonString = abbreviationsConverter.ExtractData(abbreviationFiles);
FileLoader.SaveConfigurationJson(abbreviationsJsonString, "abbreviations.json");