using LinkRouter.Launching;
using LinkRouter.Routing;
using static LinkRouter.Tests.TestRoutes;

namespace LinkRouter.Tests;

public class TargetTests
{
    [Fact]
    public void Describe_ChromiumProfile_PassesProfileDirectoryBeforeUrl()
    {
        // Act
        var command = CommandFor(Work);

        // Assert
        command.ShouldBe("chrome.exe --profile-directory=Profile 2 https://example.com");
    }

    [Fact]
    public void Describe_FirefoxProfile_PassesProfileNameBeforeUrl()
    {
        // Act
        var command = CommandFor(FirefoxWork);

        // Assert
        command.ShouldBe("firefox.exe -P work https://example.com");
    }

    [Fact]
    public void Describe_RouteWithoutProfile_PassesOnlyUrl()
    {
        // Act
        var command = CommandFor(Edge);

        // Assert
        command.ShouldBe("msedge.exe https://example.com");
    }

    [Fact]
    public void Describe_OtherBrowserWithProfile_PassesOnlyUrl()
    {
        // Act
        var command = CommandFor(Portable with { Profile = "ignored" });

        // Assert
        command.ShouldBe("browser.exe https://example.com");
    }

    [Theory]
    [InlineData("C:\\Edge\\msedge.exe", nameof(BrowserKind.Chromium), "--inprivate")]
    [InlineData("C:\\Opera\\opera.exe", nameof(BrowserKind.Chromium), "--private")]
    [InlineData("C:\\Vivaldi\\vivaldi.exe", nameof(BrowserKind.Chromium), "--incognito")]
    [InlineData("C:\\Firefox\\firefox.exe", nameof(BrowserKind.Firefox), "-private-window")]
    [InlineData("C:\\Other\\browser.exe", nameof(BrowserKind.Other), null)]
    public void PrivateFlag_Browser_ReturnsItsFlag(string path, string kind, string? expected)
    {
        // Act
        var flag = Target.PrivateFlag(new Route(path, Profile: null, Enum.Parse<BrowserKind>(kind)));

        // Assert
        flag.ShouldBe(expected);
    }

    [Fact]
    public void Describe_PrivateWithExtraArguments_PutsExtrasThenFlagJustBeforeUrl()
    {
        // Act
        var command = CommandFor(FirefoxWork with { Private = true, ExtraArguments = "-new-instance" });

        // Assert
        command.ShouldBe("firefox.exe -P work -new-instance -private-window https://example.com");
    }

    [Fact]
    public void Describe_PrivateButFlagUnknown_OpensNormally()
    {
        // Act
        var command = CommandFor(Portable with { Private = true });

        // Assert
        command.ShouldBe("browser.exe https://example.com");
    }

    static string CommandFor(Route route) => new Target(route, "https://example.com").Describe();
}
