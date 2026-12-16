using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class TemplateHelpersTests
{
    [Fact]
    public void FindTemplate_WithCountryWithTemplate_ShouldReturnTemplate()
    {
        // Arrange
        var address = new Address
        {
            CountryCode = "DO",
        }.ToInternalAddress();

        // Act
        var result = TemplateHelpers.FindTemplate(address);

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
        var result = TemplateHelpers.FindTemplate(address);

        // Assert
        result.FallbackTemplate.Should().Contain("""
                                            {{{attention}}}
                                            {{{house}}}
                                            {{{road}}} {{{house_number}}}
                                            {{{place}}}
                                            {{#first}} {{{suburb}}} || {{{city_district}}} || {{{neighbourhood}}} || {{{island}}} {{/first}}
                                            {{#first}} {{{city}}} || {{{town}}} || {{{village}}} || {{{hamlet}}} || {{{municipality}}} {{/first}}
                                            {{#first}} {{{county}}} || {{{state_district}}} || {{{state}}} || {{{region}}} || {{{island}}}, {{{archipelago}}} {{/first}}
                                            {{{country}}}
                                            """.ReplaceLineEndings("\n"));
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
        var result = TemplateHelpers.ChooseTemplateText(template, address);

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
        var result = TemplateHelpers.ChooseTemplateText(template, address);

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
        var result = TemplateHelpers.ChooseTemplateText(template, address);

        // Assert
        result.Should().Contain("""
                                {{{attention}}}
                                {{{house}}}
                                {{#first}} {{{road}}} || {{{place}}} || {{{hamlet}}} {{/first}} {{{house_number}}}
                                {{{postcode}}} {{#first}} {{{postal_city}}} || {{{town}}} || {{{city}}} || {{{village}}} || {{{municipality}}} || {{{hamlet}}} || {{{county}}} || {{{state}}} {{/first}}
                                {{{archipelago}}}
                                {{{country}}}
                                """.ReplaceLineEndings("\n"));
    }

    [Fact]
    public void ChooseTemplateText_WithCountryWithoutTemplateAndMissingData_ShouldReturnDefaultFallbackAddressTemplate()
    {
        // Arrange
        var template = new Template();

        var address = new Address().ToInternalAddress();

        // Act
        var result = TemplateHelpers.ChooseTemplateText(template, address);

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
                                """.ReplaceLineEndings("\n"));
    }
}