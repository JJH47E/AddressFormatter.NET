using AddressFormatter.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class AddressFormatterTests
{
    private readonly AddressFormatter _sut;

    public AddressFormatterTests()
    {
        FormatterConfiguration.LoadConfiguration();
        _sut = new AddressFormatter();
    }

    [Fact]
    public void DetermineCountryCode_WithCountryCode_ShouldConvertToUpperCase()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "cz"
        };

        // Act
        _sut.DetermineCountryCode(address);

        // Assert
        address.CountryCode.Should().Be("CZ");
    }
}