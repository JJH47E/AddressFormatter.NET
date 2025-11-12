using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AwesomeAssertions;

namespace AddressFormatter.UnitTests;

public class RendererTests
{
    [Fact]
    public void RenderTemplate_WithAddress_ShouldRenderAppropriateTemplate()
    {
        // Arrange
        var address = new Address
        {
            Road = "House",
        }.ToInternalAddress();
        
        // Act
        var result = Renderer.Render(new Template(), address);

        // Assert
        result.Should().Be("House\n");
    }

    [Fact]
    public void RenderTemplate_WithFirstModifier_ShouldApplyModifier()
    {
        // Arrange
        var address = new Address
        {
            City = "City",
            Village = "Village",
        }.ToInternalAddress();
        
        // Act
        var result = Renderer.Render(new Template(), address);

        // Assert
        result.Should().Be("City\n");
    }

    [Fact]
    public void RenderTemplate_WithPostFormatReplace_ShouldApplyReplace()
    {
        // Arrange
        var address = new Address
        {
            Road = "House"
        }.ToInternalAddress();

        var template = new Template
        {
            PostFormatReplace = new[]
            {
                new[] { "^House", "Building" }
            }
        };
        
        // Act
        var result = Renderer.Render(template, address);

        // Assert
        result.Should().Be("Building\n");
    }

    [Fact]
    public void RenderTemplate_WithEmptyTemplateOutput_ShouldFallbackToConcatenation()
    {
        // Arrange
        var address = new Address().ToInternalAddress();
        address["pub"] = "House";

        var template = new Template
        {
            FallbackTemplate = string.Empty
        };
        
        // Act
        var result = Renderer.Render(template, address);

        // Assert
        result.Should().Be("House\n");
    }
}