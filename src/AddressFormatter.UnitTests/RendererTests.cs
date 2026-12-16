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

    [Fact]
    public void RenderTemplate_WithRepeatedCommaSeparatedChunks_ShouldDedupeWithinLine()
    {
        // Arrange
        var address = new Address
        {
            Road = "Calle 2",
            City = "Limón",
            Neighbourhood = "Barrio Hospital"
        }.ToInternalAddress();

        var template = new Template
        {
            AddressTemplate = "{{{road}}}\n{{{city}}}, {{{city}}}, {{{neighbourhood}}}\n"
        };

        // Act
        var result = Renderer.Render(template, address);

        // Assert
        result.Should().Be("Calle 2\nLimón, Barrio Hospital\n");
    }

    [Fact]
    public void RenderTemplate_WithRepeatedLines_ShouldDedupeLines()
    {
        // Arrange
        var address = new Address
        {
            Road = "Main Street",
            City = "Springfield"
        }.ToInternalAddress();

        var template = new Template
        {
            AddressTemplate = "{{{road}}}\n{{{city}}}\n{{{city}}}\n"
        };

        // Act
        var result = Renderer.Render(template, address);

        // Assert
        result.Should().Be("Main Street\nSpringfield\n");
    }

    [Fact]
    public void RenderTemplate_WithNewYorkRepeated_ShouldNotDedupeNewYork()
    {
        // Arrange
        var address = new Address
        {
            Road = "Broadway",
            City = "New York",
            State = "New York"
        }.ToInternalAddress();

        var template = new Template
        {
            AddressTemplate = "{{{road}}}\n{{{city}}}, {{{state}}}\n"
        };

        // Act
        var result = Renderer.Render(template, address);

        // Assert
        result.Should().Be("Broadway\nNew York, New York\n");
    }
}