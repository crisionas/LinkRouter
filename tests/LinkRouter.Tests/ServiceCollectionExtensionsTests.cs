using LinkRouter.Launching;
using Microsoft.Extensions.DependencyInjection;

namespace LinkRouter.Tests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddLinkRouter_BuildWithValidation_ResolvesLinkOpener()
    {
        // Arrange
        var options = new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true };
        using var services = new ServiceCollection()
            .AddLinkRouter()
            .BuildServiceProvider(options);

        // Act
        var opener = services.GetService<LinkOpener>();

        // Assert
        opener.ShouldNotBeNull();
    }
}
