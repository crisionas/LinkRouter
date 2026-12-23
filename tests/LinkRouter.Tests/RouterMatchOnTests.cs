using LinkRouter.Routing;
using static LinkRouter.Tests.TestRoutes;

namespace LinkRouter.Tests;

public class RouterMatchOnTests
{
    static readonly ClickOrigin FromTeams = new("ms-teams", "Chat | Acme Corp | Microsoft Teams", ShiftDown: false);

    [Theory]
    [InlineData(nameof(MatchOn.Host), "acme", "https://acme.example/x", true)]
    [InlineData(nameof(MatchOn.Host), "acme", "https://example.com/?next=acme", false)]
    [InlineData(nameof(MatchOn.Path), "/browse/", "https://example.com/browse/X-1", true)]
    [InlineData(nameof(MatchOn.Path), "example", "https://example.com/", false)]
    [InlineData(nameof(MatchOn.App), "MS-TEAMS", "https://example.com", true)]
    [InlineData(nameof(MatchOn.App), "outlook", "https://example.com", false)]
    [InlineData(nameof(MatchOn.WindowTitle), "acme corp", "https://example.com", true)]
    [InlineData(nameof(MatchOn.Url), "  ", "https://example.com", false)]
    public void Pick_RuleOnPart_MatchesOnlyThatPart(string on, string pattern, string link, bool matches)
    {
        // Arrange
        var config = new Config(Personal, [new Rule(pattern, Work, Enum.Parse<MatchOn>(on))]);

        // Act
        var route = Router.Pick(config, link, FromTeams);

        // Assert
        route.ShouldBe(matches ? Work : Personal);
    }

    [Fact]
    public void Pick_AppRuleAndClickOriginUnknown_ReturnsDefault()
    {
        // Arrange
        var config = new Config(Personal, [new Rule("teams", Work, MatchOn.App)]);

        // Act
        var route = Router.Pick(config, "https://example.com", ClickOrigin.None);

        // Assert
        route.ShouldBe(Personal);
    }
}
