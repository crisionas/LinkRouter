using System.Diagnostics;
using System.Windows.Media;
using LinkRouter.Browsers;
using LinkRouter.Routing;

namespace LinkRouter.UI;

sealed record BrowserOption(string Label, Route Route, ImageSource? Icon, bool Added = false)
{
    public string Detail => Route.BrowserPath;

    public static BrowserOption For(string label, Route route, bool added = false) =>
        new(label, route, BrowserIcons.For(route.BrowserPath), added);

    public static BrowserOption For(BrowserProfile profile)
    {
        var icon = profile.IconPath is { } path ? BrowserIcons.FromFile(path) : null;
        return new(profile.Label, profile.Route, icon ?? BrowserIcons.For(profile.Route.BrowserPath));
    }

    public static string Describe(Route route)
    {
        var found = File.Exists(route.BrowserPath);
        var product = found ? FileVersionInfo.GetVersionInfo(route.BrowserPath).ProductName : null;
        var name = string.IsNullOrWhiteSpace(product) ? Path.GetFileNameWithoutExtension(route.BrowserPath) : product;
        var label = route.Profile is { } profile ? $"{name} — {profile}" : name;
        return found ? label : $"{label} (not found)";
    }
}
