using LinkRouter.Routing;

namespace LinkRouter.Launching;

record Target(Route Route, string Url)
{
    // The private flag goes right before the link: Firefox reads the next argument as the page to open.
    public IReadOnlyList<string> Arguments() =>
    [
        .. ProfileArguments(),
        .. CommandLine.Split(Route.ExtraArguments),
        .. Route.Private && PrivateFlag(Route) is { } flag ? [flag] : Array.Empty<string>(),
        Url,
    ];

    public string Describe() => $"{Route.BrowserPath} {string.Join(' ', Arguments())}";

    public static string? PrivateFlag(Route route) =>
        Path.GetFileNameWithoutExtension(route.BrowserPath).ToUpperInvariant() switch
        {
            "MSEDGE" => "--inprivate",
            "OPERA" => "--private",
            _ when route.Kind == BrowserKind.Chromium => "--incognito",
            _ when route.Kind == BrowserKind.Firefox => "-private-window",
            _ => null,
        };

    IReadOnlyList<string> ProfileArguments() =>
        Route switch
        {
            { Kind: BrowserKind.Chromium, Profile: { } profile } => [$"--profile-directory={profile}"],
            { Kind: BrowserKind.Firefox, Profile: { } profile } => ["-P", profile],
            _ => [],
        };
}
