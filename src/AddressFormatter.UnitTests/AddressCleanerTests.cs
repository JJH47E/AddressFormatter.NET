using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class AddressCleanerTests
{
    [Fact]
    public void GetStateCode_WithStateThatHasCode_ShouldReturnStateCode()
    {
        // Arrange/Act
        var result = AddressCleaner.GetStateCode("Alabama", "US");

        // Assert
        result.Should().Be("AL");
    }

    [Fact]
    public void GetStateCode_WithCountryWithoutStateCodes_ShouldReturnNull()
    {
        // Arrange/Act
        var result = AddressCleaner.GetStateCode("Pardubice", "CZ");

        // Assert
        result.Should().Be(null);
    }
    
    [Fact]
    public void GetStateCode_WithStateDoesNotExist_ShouldReturnNull()
    {
        // Arrange/Act
        var result = AddressCleaner.GetStateCode("Husky", "US");

        // Assert
        result.Should().Be(null);
    }

    [Fact]
    public void GetCountyCode_WithCountyWithCode_ShouldReturnCode()
    {
        // Arrange/Act
        var result = AddressCleaner.GetCountyCode("Alessandria", "IT");

        // Assert
        result.Should().Be("AL");
    }

    [Fact]
    public void GetCountyCode_WithCountryWithoutCountyCodes_ShouldReturnNull()
    {
        // Arrange/Act
        var result = AddressCleaner.GetCountyCode("Pardubice", "CZ");

        // Assert
        result.Should().Be(null);
    }

    [Fact]
    public void GetCountyCode_WithNonExistentCounty_ShouldReturnNull()
    {
        // Arrange/Act
        var result = AddressCleaner.GetCountyCode("Calcio", "IT");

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address);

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
        var result = AddressCleaner.CleanupInput(address, replacements);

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
        var result = AddressCleaner.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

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
        var result = AddressCleaner.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result.CountryCode.Should().Be("JP");
    }

    [Fact]
    public void CleanupInput_WithAbbreviate_ShouldAbbreviateWordsAfterWhitespace()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "US",
            Road = "Fifth Avenue"
        }.ToInternalAddress();

        // Act
        var result = AddressCleaner.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result.Road.Should().Be("Fifth Ave");
    }

    [Fact]
    public void CleanupInput_WithAbbreviate_ShouldAbbreviateAtStartAndMiddleOfValue()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "US",
            Road = "Avenue of the Americas Street"
        }.ToInternalAddress();

        // Act
        var result = AddressCleaner.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result.Road.Should().Be("Ave of the Americas St");
    }

    [Fact]
    public void CleanupInput_WithAbbreviate_ShouldNotAbbreviatePartialWords()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "US",
            Road = "Streetsboro Road"
        }.ToInternalAddress();

        // Act
        var result = AddressCleaner.CleanupInput(address, [], new AddressFormatterOptions { Abbreviate = true });

        // Assert
        result.Road.Should().StartWith("Streetsboro");
    }

    [Fact]
    public void GetCountyCode_WithCountyContainingKnownName_ShouldReturnCountyCode()
    {
        // Arrange/Act
        var result = AddressCleaner.GetCountyCode("Città metropolitana di Firenze", "IT");

        // Assert
        result.Should().Be("FI");
    }

    [Fact]
    public void CleanupInput_WithReplacementsCalledRepeatedly_ShouldGiveSameResult()
    {
        // Arrange
        var replacements = new[]
        {
            new[] { "city=^Alt-", "" },
            new[] { "Strasse$", "Str." }
        };

        for (var i = 0; i < 3; i++)
        {
            var address = new Address
            {
                City = "Alt-Berlin",
                Road = "Hauptstrasse"
            }.ToInternalAddress();
            address["place"] = "Alt-Platz Strasse";

            // Act
            var result = AddressCleaner.CleanupInput(address, replacements);

            // Assert
            result.City.Should().Be("Berlin");
            result.Road.Should().Be("Hauptstrasse");
            result["place"].Should().Be("Alt-Platz Str.");
        }
    }
}