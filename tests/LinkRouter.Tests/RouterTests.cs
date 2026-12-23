using LinkRouter.Routing;
using static LinkRouter.Tests.TestRoutes;

namespace LinkRouter.Tests;

public class RouterTests
{
    static readonly Config Rules = new(
        Personal,
        [
            new Rule("ACME.atlassian.net", Work),
            new Rule(@"regex:^https://dev\.azure\.com/contoso/", Edge),
            new Rule("atlassian.net", Edge),
        ]);

    [Fact]
    public void Pick_LinkContainsRuleTextInOtherCase_ReturnsRuleTarget()
    {
        // Arrange
        const string Url = "https://acme.atlassian.net/browse/X-1";

        // Act
        var route = Router.Pick(Rules, Url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Work);
    }

    [Fact]
    public void Pick_RegexRuleMatches_ReturnsRuleTarget()
    {
        // Arrange
        const string Url = "https://dev.azure.com/contoso/project";

        // Act
        var route = Router.Pick(Rules, Url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Edge);
    }

    [Fact]
    public void Pick_AnchoredRegexTextLaterInLink_ReturnsDefault()
    {
        // Arrange
        const string Url = "https://example.com/?next=https://dev.azure.com/contoso/";

        // Act
        var route = Router.Pick(Rules, Url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Personal);
    }

    [Fact]
    public void Pick_RegexRuleTimesOut_SkipsTheRule()
    {
        // Arrange
        var config = new Config(Personal, [new Rule("regex:^(a+)+$", Work)]);
        var url = new string('a', 40) + "!";

        // Act
        var route = Router.Pick(config, url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Personal);
    }

    [Fact]
    public void Pick_SeveralRulesMatch_ReturnsFirstRuleTarget()
    {
        // Arrange
        const string Url = "https://acme.atlassian.net/wiki";

        // Act
        var route = Router.Pick(Rules, Url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Work);
    }

    [Fact]
    public void Pick_NoRuleMatches_ReturnsDefault()
    {
        // Arrange
        const string Url = "https://example.com";

        // Act
        var route = Router.Pick(Rules, Url, ClickOrigin.None);

        // Assert
        route.ShouldBe(Personal);
    }

    [Fact]
    public void Pick_NoRuleMatchesAndNoDefault_ReturnsNull()
    {
        // Arrange
        var config = new Config(Default: null, [new Rule("acme", Work)]);

        // Act
        var route = Router.Pick(config, "https://example.com", ClickOrigin.None);

        // Assert
        route.ShouldBeNull();
    }

    [Theory]
    [InlineData("plain(", true)]
    [InlineData(@"regex:^https://dev\.azure\.com/", true)]
    [InlineData("regex:(", false)]
    [InlineData("REGEX:[", false)]
    public void IsValid_Pattern_ReportsWhetherItCanBeUsed(string pattern, bool expected)
    {
        // Act
        var valid = Router.IsValid(pattern);

        // Assert
        valid.ShouldBe(expected);
    }
}
