using AddressFormatter.Core.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class AddressFormatterTests
{
    private readonly Core.AddressFormatter _formatter;

    public AddressFormatterTests()
    {
        _formatter = new Core.AddressFormatter();
    }

    [Fact]
    public void Format_FullFledgedExample_ShouldReturnFormattedAddress()
    {
        // Arrange
        var address = new Address
        {
            City = "Antwerp",
            CityDistrict = "Antwerpen",
            Country = "Belgium",
            CountryCode = "be",
            County = "Antwerp",
            HouseNumber = "63",
            Neighbourhood = "Sint-Andries",
            Postcode = "2000",
            Road = "Vrijheidstraat",
            State = "Flanders",
            CustomComponents = new Dictionary<string, string?>
            {
                { "restaurant", "Meat & Eat" }
            }
        };

        // Act
        var result = _formatter.Format(address);

        // Assert
        result.Should().Be("Meat & Eat\nVrijheidstraat 63\n2000 Antwerp\nBelgium\n");
    }
    
    [Fact]
    public void Format_MinimalExample_ShouldReturnFormattedAddress()
    {
        // Arrange
        var address = new Address
        {
            Road = "Vrijheidstraat"
        };

        // Act
        var result = _formatter.Format(address);

        // Assert
        result.Should().Be("Vrijheidstraat\n");
    }

    [Fact]
    public void Format_CountryCodeAsOption_ShouldAllowOverride()
    {
        // Arrange
        var address = new Address
        {
            City = "Antwerp",
            CityDistrict = "Antwerpen",
            Country = "Belgium",
            CountryCode = "be",
            County = "Antwerp",
            HouseNumber = "63",
            Neighbourhood = "Sint-Andries",
            Postcode = "2000",
            Road = "Vrijheidstraat",
            State = "Flanders",
            CustomComponents = new Dictionary<string, string?>
            {
                { "restaurant", "Meat & Eat" }
            }
        };

        // Act
        var result = _formatter.Format(address, new AddressFormatterOptions
        {
            CountryCode = "US"
        });

        // Assert
        result.Should().Be("Meat & Eat\n63 Vrijheidstraat\nAntwerp, Flanders 2000\nBelgium\n");
    }

    [Fact]
    public void Format_InvalidCountryCode_ShouldNotCrash()
    {
        // Arrange
        var address = new Address
        {
            City = "Antwerp",
            CityDistrict = "Antwerpen",
            Country = "Belgium",
            CountryCode = "yu",
            County = "Antwerp",
            HouseNumber = "63",
            Neighbourhood = "Sint-Andries",
            Postcode = "2000",
            Road = "Vrijheidstraat",
            State = "Flanders",
            CustomComponents = new Dictionary<string, string?>
            {
                { "restaurant", "Meat & Eat" }
            }
        };

        // Act
        var result = _formatter.Format(address);

        // Assert
        result.Should().Be("Meat & Eat\nVrijheidstraat 63\n2000 Antwerp\nBelgium\n");
    }

    [Fact]
    public void Format_InvalidCountry_ShouldUseFallback()
    {
        // Arrange
        var address = new Address
        {
            City = "Antwerp",
            CityDistrict = "Antwerpen",
            Country = "Belgium",
            CountryCode = "yu",
            County = "Antwerp",
            HouseNumber = "63",
            Neighbourhood = "Sint-Andries",
            Postcode = "2000",
            Road = "Vrijheidstraat",
            State = "Flanders",
            CustomComponents = new Dictionary<string, string?>
            {
                { "restaurant", "Meat & Eat" }
            }
        };

        // Act
        var result = _formatter.Format(address, new AddressFormatterOptions
        {
            FallbackCountryCode = "US"
        });

        // Assert
        result.Should().Be("Meat & Eat\n63 Vrijheidstraat\nAntwerp, Flanders 2000\nBelgium\n");
    }

    [Fact]
    public void Format_ValidCountryCode_ShouldNotUseFallback()
    {
        // Arrange
        var address = new Address
        {
            City = "Antwerp",
            CityDistrict = "Antwerpen",
            Country = "Belgium",
            CountryCode = "be",
            County = "Antwerp",
            HouseNumber = "63",
            Neighbourhood = "Sint-Andries",
            Postcode = "2000",
            Road = "Vrijheidstraat",
            State = "Flanders",
            CustomComponents = new Dictionary<string, string?>
            {
                { "restaurant", "Meat & Eat" }
            }
        };

        // Act
        var result = _formatter.Format(address, new AddressFormatterOptions
        {
            FallbackCountryCode = "US"
        });

        // Assert
        result.Should().Be("Meat & Eat\nVrijheidstraat 63\n2000 Antwerp\nBelgium\n");
    }
}