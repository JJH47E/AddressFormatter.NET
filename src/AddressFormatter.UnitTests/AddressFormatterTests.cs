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
}