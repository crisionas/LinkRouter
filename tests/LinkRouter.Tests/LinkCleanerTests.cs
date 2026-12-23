using LinkRouter.Routing;

namespace LinkRouter.Tests;

public class LinkCleanerTests
{
    [Theory]
    [InlineData("https://example.com/a?id=1&utm_source=x&UTM_Medium=y", "https://example.com/a?id=1")]
    [InlineData("https://example.com/a?fbclid=1&gclid=2#part", "https://example.com/a#part")]
    [InlineData("https://example.com/a?id=1#utm_source=x", "https://example.com/a?id=1#utm_source=x")]
    [InlineData("https://example.com/a?a=1&b=2", "https://example.com/a?a=1&b=2")]
    [InlineData(
        "https://nam02.safelinks.protection.outlook.com/?url=https%3A%2F%2Fexample.com%2Fa&data=1",
        "https://example.com/a")]
    [InlineData(
        "https://statics.teams.cdn.office.net/evergreen-assets/safelinks/1/atp-safelinks.html?url=https%3A%2F%2Fexample.com",
        "https://example.com")]
    [InlineData("https://www.google.com/url?q=https://example.com/a?utm_source=g&sa=D", "https://example.com/a")]
    [InlineData("https://www.google.com/search?q=https://example.com", "https://www.google.com/search?q=https://example.com")]
    [InlineData(
        "https://eur01.safelinks.protection.outlook.com/?url=javascript%3Aalert(1)",
        "https://eur01.safelinks.protection.outlook.com/?url=javascript%3Aalert(1)")]
    [InlineData("not a link", "not a link")]
    public void Clean_Link_UnwrapsRedirectsAndDropsTracking(string link, string expected)
    {
        // Act
        var cleaned = LinkCleaner.Clean(link);

        // Assert
        cleaned.ShouldBe(expected);
    }
}
