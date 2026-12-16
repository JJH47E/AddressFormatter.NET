using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class AddressHelpersTests
{
    [Fact]
    public void DetermineCountryCode_WithCountryCode_ShouldConvertToUpperCase()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "cz"
        }.ToInternalAddress();

        // Act
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("czx");
    }

    [Fact]
    public void DetermineCountryCode_WithNoCountry_ShouldNotModify()
    {
        // Arrange
        var address = new Address().ToInternalAddress();

        // Act
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.DetermineCountryCode(address);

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
        AddressHelpers.NormalizeComponentKeys(address);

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
        AddressHelpers.ApplyAliases(address);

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
        AddressHelpers.ApplyAliases(address);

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
        AddressHelpers.ApplyAliases(address);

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
        AddressHelpers.ApplyAliases(address);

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
        AddressHelpers.ApplyAliases(address);

        // Assert
        address.District.Should().Be("123");
        address.StateDistrict.Should().Be("123");
    }
}