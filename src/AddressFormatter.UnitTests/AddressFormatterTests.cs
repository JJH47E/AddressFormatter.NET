using AddressFormatter.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class AddressFormatterTests
{
    private readonly AddressFormatter _sut;

    public AddressFormatterTests()
    {
        _sut = new AddressFormatter();
    }

    [Fact]
    public void DetermineCountryCode_WithCountryCode_ShouldConvertToUpperCase()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "cz"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("CZ");
    }

    [Fact]
    public void DetermineCountryCode_WithStrangeInput_ShouldNotModify()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "czx"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("czx");
    }

    [Fact]
    public void DetermineCountryCode_WithNoCountry_ShouldNotModify()
    {
        // Arrange
        var address = new Address().ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().BeNull();
    }

    [Fact]
    public void DetermineCountryCode_WithUKCountryCode_ShouldUpdateCountryCodeToGB()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "UK"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("GB");
    }

    [Fact]
    public void DetermineCountryCode_WithApplyCountry_ShouldUseApplyCountry()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "LI"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("CH");
    }

    [Fact]
    public void DetermineCountryCode_WithChangeCountry_ShouldUseChangeCountry()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "MF",
            Country = "Collectivité de Saint-Martin"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("FR");
        address.Country.Should().Be("France");
    }

    [Fact]
    public void DetermineCountryCode_WithReplaceComponent_ShouldUseReplaceComponent()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "sh",
            Country = "Saint Helena, Ascension and Tristan da Cunha",
            State = "Saint Helena"
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.Country.Should().Be("Saint Helena, United Kingdom");
    }

    [Fact]
    public void DetermineCountryCode_WithComponentNameNotPresent_ShouldReplaceComponentName()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "sh",
            Country = "Saint Helena, Ascension and Tristan da Cunha",
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.Country.Should().Be(", United Kingdom");
    }

    [Fact]
    public void DetermineCountryCode_WithSintMaarten_ShouldReplaceCountryCode()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "NL",
            State = "Sint Maarten",
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("SX");
    }

    [Fact]
    public void DetermineCountryCode_WithCuracao_ShouldReplaceCountryCode()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "NL",
            State = "Curaçao",
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("CW");
    }

    [Fact]
    public void DetermineCountryCode_WithAruba_ShouldReplaceCountryCode()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "NL",
            State = "Aruba",
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("AW");
    }

    [Fact]
    public void DetermineCountryCode_WithNoSpecialCaseForNL_ShouldNotReplace()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "NL",
            State = "Not A-ruba",
        }.ToInternalAddress();

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("NL");
    }
    
    [Theory]
    [InlineData("streetNumber", "street_number")]
    [InlineData("houseNumber", "house_number")]
    [InlineData("publicBuilding", "public_building")]
    [InlineData("streetName", "street_name")]
    [InlineData("roadReference", "road_reference")]
    [InlineData("roadReferenceIntl", "road_reference_intl")]
    [InlineData("cityDistrict", "city_district")]
    [InlineData("localAdministrativeArea", "local_administrative_area")]
    [InlineData("countyCode", "county_code")]
    [InlineData("stateDistrict", "state_district")]
    [InlineData("stateCode", "state_code")]
    [InlineData("countryName", "country_name")]
    [InlineData("countryCode", "country_code")]
    public void NormalizeComponentKeys_WithKeysWithAlias_ShouldNormalizeThem(string aliasedName, string expectedName)
    {
        // Arrange
        const string expectedValue = "value-123";
        var address = new Address().ToInternalAddress();
        address[aliasedName] = expectedValue;

        // Act
        _sut.NormalizeComponentKeys(address);

        // Assert
        address.Should().ContainKey(expectedName);
        address[expectedName].Should().Be(expectedValue);
        address.Should().NotContainKey("attention");
    }

    [Fact]
    public void ApplyAliases_WithAlias_ShouldApplyAlias()
    {
        // Arrange
        var address = new Address
        {
            StreetNumber = "123"
        }.ToInternalAddress();

        // Act
        _sut.ApplyAliases(address);

        // Assert
        address.HouseNumber.Should().Be("123");
    }

    [Fact]
    public void ApplyAliases_WithHouseNumberKeyTypo_ShouldApplyAlias()
    {
        // Arrange
        var address = new Address().ToInternalAddress();
        // ReSharper disable once StringLiteralTypo
        address["housenumber"] = "123";

        // Act
        _sut.ApplyAliases(address);

        // Assert
        address.HouseNumber.Should().Be("123");
    }

    [Fact]
    public void ApplyAliases_WithExistingValue_ShouldNotOverrideAlias()
    {
        // Arrange
        var address = new Address
        {
            StreetNumber = "123",
            HouseNumber = "456"
        }.ToInternalAddress();

        // Act
        _sut.ApplyAliases(address);

        // Assert
        address.HouseNumber.Should().Be("456");
    }

    [Fact]
    public void ApplyAliases_WithCountryThatDoesNotNeedSpecialDistrictAlias_ShouldNotOverrideAlias()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "br",
            Neighbourhood = "123"
        }.ToInternalAddress();

        // Act
        _sut.ApplyAliases(address);

        // Assert
        address.District.Should().BeNull();
        address.StateDistrict.Should().BeNull();
    }

    [Fact]
    public void ApplyAliases_WithCountryThatNeedsSpecialDistrictAlias_ShouldUseStateDistrict()
    {
        // Arrange
        var address = new Address
        {
            District = "123"
        }.ToInternalAddress();

        // Act
        _sut.ApplyAliases(address);

        // Assert
        address.District.Should().Be("123");
        address.StateDistrict.Should().Be("123");
    }

    [Fact]
    public void GetStateCode_WithStateThatHasCode_ShouldReturnStateCode()
    {
        // Arrange/Act
        var result = _sut.GetStateCode("Alabama", "US");

        // Assert
        result.Should().Be("AL");
    }

    [Fact]
    public void GetStateCode_WithCountryWithoutStateCodes_ShouldReturnNull()
    {
        // Arrange/Act
        var result = _sut.GetStateCode("Pardubice", "CZ");

        // Assert
        result.Should().Be(null);
    }
    
    [Fact]
    public void GetStateCode_WithStateDoesNotExist_ShouldReturnNull()
    {
        // Arrange/Act
        var result = _sut.GetStateCode("Husky", "US");

        // Assert
        result.Should().Be(null);
    }

    [Fact]
    public void GetCountyCode_WithCountyWithCode_ShouldReturnCode()
    {
        // Arrange/Act
        var result = _sut.GetCountyCode("Alessandria", "IT");

        // Assert
        result.Should().Be("AL");
    }

    [Fact]
    public void GetCountyCode_WithCountryWithoutCountyCodes_ShouldReturnNull()
    {
        // Arrange/Act
        var result = _sut.GetCountyCode("Pardubice", "CZ");

        // Assert
        result.Should().Be(null);
    }

    [Fact]
    public void GetCountyCode_WithNonExistentCounty_ShouldReturnNull()
    {
        // Arrange/Act
        var result = _sut.GetCountyCode("Calcio", "IT");

        // Assert
        result.Should().Be(null);
    }
    
    [Fact]
    public void CleanupInput_WithNumericCountry_ShouldReplaceCountryWithState()
    {
        // Arrange
        var address = new Address
        {
            Country = "123",
            State = "Slovakia"
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Country.Should().Be("Slovakia");
    }
    
    [Fact]
    public void CleanupInput_WithState_ShouldDetermineStateCode()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "US",
            State = "Alabama"
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.StateCode.Should().Be("AL");
    }
    
    [Fact]
    public void CleanupInput_WithAddressInDC_ShouldCleanupAddress()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "US",
            State = "Washington D.C."
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.StateCode.Should().Be("DC");
        result.State.Should().Be("District of Columbia");
        result.City.Should().Be("Washington");
    }
    
    [Fact]
    public void CleanupInput_WithCounty_ShouldDetermineCountyCode()
    {
        // Arrange
        var address = new Address
        {
            County = "Alessandria",
            CountryCode = "IT"
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.CountyCode.Should().Be("AL");
    }
    
    [Fact]
    public void CleanupInput_WithUnknownComponents_ShouldPutTogetherAttention()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "IT"
        }.ToInternalAddress();

        address["pub"] = "Pub";
        address["name"] = "Henry";
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Attention.Should().Be("Pub, Henry");
    }
    
    [Fact]
    public void CleanupInput_WithLongPostcode_ShouldDropLongPostcode()
    {
        // Arrange
        var address = new Address
        {
            Postcode = "abcdefghijklmnopqrstuvwxyz",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Postcode.Should().BeNull();
    }
    
    [Fact]
    public void CleanupInput_WithMultiplePostcodes_ShouldDropMultiple()
    {
        // Arrange
        var address = new Address
        {
            Postcode = "1234;5678",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Postcode.Should().BeNull();
    }
    
    [Fact]
    public void CleanupInput_WithCommaSeparatedMultiplePostcodes_ShouldPickFirst()
    {
        // Arrange
        var address = new Address
        {
            Postcode = "12345,56789",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Postcode.Should().Be("12345");
    }
    
    [Fact]
    public void CleanupInput_WithKeysLookingLikeUrl_ShouldDropKeys()
    {
        // Arrange
        var address = new Address
        {
            Postcode = "http://google.com",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address);

        // Assert
        result.Postcode.Should().BeNull();
    }
    
    [Fact]
    public void CleanupInput_WithReplacements_ShouldApplyReplacements()
    {
        // Arrange
        var address = new Address
        {
            City = "Alt-Berlin",
        }.ToInternalAddress();

        address["stadt"] = "Stadtteil Hamburg";
        address["place"] = "Alt-Berlin";
        address["platz"] = "Bonn";

        var replacements = new[]
        {
            new[] { "^Stadtteil ", "" },
            new[] { "city=Alt-Berlin", "Berlin" },
            new[] { "platz=Alt-Berlin", "Berlin" }
        };
        
        // Act
        var result = _sut.CleanupInput(address, replacements);

        // Assert
        result["stadt"].Should().Be("Hamburg");
        result["platz"].Should().Be("Bonn");
        result["place"].Should().Be("Alt-Berlin");
        result.City.Should().Be("Berlin");
    }
    
    [Fact]
    public void CleanupInput_WithAbbreviations_ShouldApplyAbbreviations()
    {
        // Arrange
        var address = new Address
        {
            City = "Alt-Berlin",
        }.ToInternalAddress();

        address["stadt"] = "Stadtteil Hamburg";
        address["place"] = "Alt-Berlin";
        address["platz"] = "Bonn";
        
        // Act
        var result = _sut.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result["platz"].Should().Be("Bonn");
    }
    
    [Fact]
    public void CleanupInput_WithUndefinedAbbreviation_ShouldNotThrow()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "JP",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result.CountryCode.Should().Be("JP");
    }

    [Fact]
    public void FindTemplate_WithCountryWithTemplate_ShouldReturnTemplate()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "DO",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.FindTemplate(address);

        // Assert
        result.PostFormatReplace.Should().HaveCount(1);
    }

    [Fact]
    public void FindTemplate_WithCountryWithoutTemplate_ShouldFallbackToDefault()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "XX",
        }.ToInternalAddress();
        
        // Act
        var result = _sut.FindTemplate(address);

        // Assert
        result.FallbackTemplate.Should().Contain("""
                                            {{{attention}}}
                                            {{{house}}}
                                            {{{road}}} {{{house_number}}}
                                            {{{place}}}
                                            {{#first}} {{{suburb}}} || {{{city_district}}} || {{{neighbourhood}}} || {{{island}}} {{/first}}
                                            {{#first}} {{{city}}} || {{{town}}} || {{{village}}} || {{{hamlet}}} || {{{municipality}}} {{/first}}
                                            {{#first}} {{{county}}} || {{{state_district}}} || {{{state}}} || {{{region}}} || {{{island}}}, {{{archipelago}}} {{/first}}
                                            """);
    }
    
    [Fact]
    public void ChooseTemplateText_WithCountryWithTemplate_ShouldReturnAddressTemplate()
    {
        // Arrange
        var template = new Template
        {
            AddressTemplate = "aa"
        };

        var address = new Address
        {
            Road = "aa",
            Postcode = "123"
        }.ToInternalAddress();
        
        // Act
        var result = _sut.ChooseTemplateText(template, address);

        // Assert
        result.Should().Be("aa");
    }

    [Fact]
    public void ChooseTemplateText_WithoutEnoughData_ShouldReturnFallbackAddressTemplate()
    {
        // Arrange
        var template = new Template
        {
            AddressTemplate = "aa",
            FallbackTemplate = "fallback"
        };

        var address = new Address().ToInternalAddress();
        
        // Act
        var result = _sut.ChooseTemplateText(template, address);

        // Assert
        result.Should().Be("fallback");
    }

    [Fact]
    public void ChooseTemplateText_WithCountryWithoutTemplate_ShouldReturnDefaultAddressTemplate()
    {
        // Arrange
        var template = new Template();

        var address = new Address
        {
            Road = "aa",
            Postcode = "123"
        }.ToInternalAddress();
        
        // Act
        var result = _sut.ChooseTemplateText(template, address);

        // Assert
        result.Should().Contain("""
                                {{{attention}}}
                                {{{house}}}
                                {{#first}} {{{road}}} || {{{place}}} || {{{hamlet}}} {{/first}} {{{house_number}}}
                                {{{postcode}}} {{#first}} {{{postal_city}}} || {{{town}}} || {{{city}}} || {{{village}}} || {{{municipality}}} || {{{hamlet}}} || {{{county}}} || {{{state}}} {{/first}}
                                {{{archipelago}}}
                                {{{country}}}
                                """);
    }

    [Fact]
    public void ChooseTemplateText_WithCountryWithoutTemplateAndMissingData_ShouldReturnDefaultFallbackAddressTemplate()
    {
        // Arrange
        var template = new Template();

        var address = new Address().ToInternalAddress();
        
        // Act
        var result = _sut.ChooseTemplateText(template, address);

        // Assert
        result.Should().Contain("""
                                {{{attention}}}
                                {{{house}}}
                                {{{road}}} {{{house_number}}}
                                {{{place}}}
                                {{#first}} {{{suburb}}} || {{{city_district}}} || {{{neighbourhood}}} || {{{island}}} {{/first}}
                                {{#first}} {{{city}}} || {{{town}}} || {{{village}}} || {{{hamlet}}} || {{{municipality}}} {{/first}}
                                {{#first}} {{{county}}} || {{{state_district}}} || {{{state}}} || {{{region}}} || {{{island}}}, {{{archipelago}}} {{/first}}
                                {{{country}}}
                                """);
    }
}