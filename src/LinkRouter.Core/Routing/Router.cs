using System.Text.RegularExpressions;

namespace LinkRouter.Routing;

static class Router
{
    const string RegexPrefix = "regex:";

    // Rules are user-written, so a slow pattern must not hang a link click.
    static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(1);

    public static Route? Pick(Config config, string url, ClickOrigin origin) =>
        FirstMatch(config, url, origin)?.Target ?? config.Default;

    public static Rule? FirstMatch(Config config, string url, ClickOrigin origin) =>
        config.Rules.FirstOrDefault(r => Matches(r, url, origin));

    public static bool IsValid(string pattern)
    {
        if (!pattern.StartsWith(RegexPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        try
        {
            _ = new Regex(pattern[RegexPrefix.Length..], RegexOptions.None, MatchTimeout);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    static bool Matches(Rule rule, string url, ClickOrigin origin) =>
        !string.IsNullOrWhiteSpace(rule.Pattern) && Matches(rule.Pattern.Trim(), SubjectOf(rule.On, url, origin));

    static bool Matches(string pattern, string text)
    {
        if (!pattern.StartsWith(RegexPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return text.Contains(pattern, StringComparison.OrdinalIgnoreCase);
        }

        try
        {
            return Regex.IsMatch(text, pattern[RegexPrefix.Length..], RegexOptions.IgnoreCase, MatchTimeout);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    static string SubjectOf(MatchOn on, string url, ClickOrigin origin) =>
        on switch
        {
            MatchOn.Host => Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.Host : "",
            MatchOn.Path => Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.PathAndQuery : "",
            MatchOn.App => origin.App ?? "",
            MatchOn.WindowTitle => origin.WindowTitle ?? "",
            _ => url,
        };
}
