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
}