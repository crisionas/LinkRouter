using LinkRouter.Launching;
using LinkRouter.Routing;
using LinkRouter.Tests.Fakes;
using static LinkRouter.Tests.TestRoutes;

namespace LinkRouter.Tests;

public class LinkOpenerTests
{
    static readonly Config AcmeAtWork = new(Personal, [new Rule("acme", Work)]);

    readonly RecordingLauncher launcher = new();

    [Fact]
    public void Resolve_LinkMatchesRule_ReturnsRuleRoute()
    {
        // Arrange
        var opener = OpenerFor(AcmeAtWork);

        // Act
        var resolution = opener.Resolve("https://acme.example");

        // Assert
        resolution.ShouldBe(new Resolution("https://acme.example", Work));
    }

    [Fact]
    public void Resolve_ShiftHeldOnClick_ReturnsNoRouteSoUserPicks()
    {
        // Arrange
        var opener = OpenerFor(AcmeAtWork, ClickOrigin.None with { ShiftDown = true });

        // Act
        var resolution = opener.Resolve("https://acme.example");

        // Assert
        resolution.Route.ShouldBeNull();
    }

    [Fact]
    public void Resolve_NoRuleMatchesAndNoDefault_ReturnsNoRoute()
    {
        // Arrange
        var opener = OpenerFor(new Config(Default: null, [new Rule("acme", Work)]));

        // Act
        var resolution = opener.Resolve("https://example.com");

        // Assert
        resolution.Route.ShouldBeNull();
    }

    [Fact]
    public void Resolve_CleanLinksOn_RoutesAndReturnsCleanedLink()
    {
        // Arrange
        var opener = OpenerFor(AcmeAtWork);
        const string Wrapped = "https://eur01.safelinks.protection.outlook.com/?url=https%3A%2F%2Facme.example%2Fa%3Futm_source%3Dmail&data=x";

        // Act
        var resolution = opener.Resolve(Wrapped);

        // Assert
        resolution.ShouldBe(new Resolution("https://acme.example/a", Work));
    }

    [Fact]
    public void Resolve_CleanLinksOff_KeepsLinkAsClicked()
    {
        // Arrange
        var opener = OpenerFor(AcmeAtWork with { CleanLinks = false });

        // Act
        var resolution = opener.Resolve("https://acme.example/?utm_source=mail");

        // Assert
        resolution.Url.ShouldBe("https://acme.example/?utm_source=mail");
    }

    [Fact]
    public void Launch_Target_StartsBrowserWithItsArguments()
    {
        // Arrange
        var opener = OpenerFor(AcmeAtWork);

        // Act
        opener.Launch(new Target(Work, "https://acme.example"));

        // Assert
        launcher.Commands.ShouldBe(["chrome.exe --profile-directory=Profile 2 https://acme.example"]);
    }

    LinkOpener OpenerFor(Config config, ClickOrigin? origin = null) =>
        new(new InMemorySettingsStore(config), new FixedClickOrigin(origin ?? ClickOrigin.None), launcher);
}
