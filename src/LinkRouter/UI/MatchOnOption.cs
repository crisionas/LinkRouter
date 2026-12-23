using LinkRouter.Routing;

namespace LinkRouter.UI;

sealed record MatchOnOption(MatchOn Value, string Label)
{
    public static IReadOnlyList<MatchOnOption> All { get; } =
    [
        new(MatchOn.Url, "Link contains"),
        new(MatchOn.Host, "Domain contains"),
        new(MatchOn.Path, "Path contains"),
        new(MatchOn.App, "Clicked in app"),
        new(MatchOn.WindowTitle, "Window title contains"),
    ];
}
