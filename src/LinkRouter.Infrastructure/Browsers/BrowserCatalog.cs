using LinkRouter.Routing;

namespace LinkRouter.Browsers;

sealed class BrowserCatalog(IInstalledBrowserSource source, BrowserFolders folders) : IBrowserCatalog
{
    public IReadOnlyList<BrowserProfile> Detect() =>
    [
        .. source
            .List()
            .Where(b => !IsInternetExplorer(b.ExecutablePath))
            .DistinctBy(b => b.ExecutablePath, StringComparer.OrdinalIgnoreCase)
            .OrderBy(b => b.Name, StringComparer.CurrentCultureIgnoreCase)
            .SelectMany(ProfilesOf),
    ];

    // Retired by Microsoft: on Windows 11 it opens Edge instead.
    static bool IsInternetExplorer(string exe) =>
        string.Equals(Path.GetFileName(exe), "iexplore.exe", StringComparison.OrdinalIgnoreCase);

    IEnumerable<BrowserProfile> ProfilesOf(InstalledBrowser browser)
    {
        var (kind, profiles, userData) = Inspect(browser.ExecutablePath);
        return profiles.Count == 0
            ? [new BrowserProfile(browser.Name, new Route(browser.ExecutablePath, Profile: null, kind))]
            : profiles.Select(p => new BrowserProfile(
                $"{browser.Name} — {p.Name}",
                new Route(browser.ExecutablePath, p.Id, kind),
                userData is null ? null : ProfileIcon(Path.Combine(userData, p.Id))));
    }

    // Chrome names it "Google Profile.ico", Edge "Edge Profile.ico".
    static string? ProfileIcon(string profileFolder)
    {
        try
        {
            return Directory.Exists(profileFolder)
                ? Directory.EnumerateFiles(profileFolder, "* Profile.ico").FirstOrDefault()
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    (BrowserKind Kind, List<ProfileEntry> Profiles, string? UserData) Inspect(string exe)
    {
        var localState = ChromiumLocalState(exe);
        if (localState is not null)
        {
            return (BrowserKind.Chromium, ChromiumProfiles.Read(localState), Path.GetDirectoryName(localState));
        }

        if (Path.GetFileName(exe).Equals("firefox.exe", StringComparison.OrdinalIgnoreCase))
        {
            var ini = Path.Combine(folders.RoamingAppData, "Mozilla", "Firefox", "profiles.ini");
            return (BrowserKind.Firefox, FirefoxProfiles.Read(ini), null);
        }

        return (BrowserKind.Other, [], null);
    }

    // Chromium browsers install to <product>\Application and keep profiles in <product>\User Data under LocalAppData.
    string? ChromiumLocalState(string exe)
    {
        var application = Path.GetDirectoryName(exe);
        if (!string.Equals(Path.GetFileName(application), "Application", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var product = Path.GetDirectoryName(application)!;
        var candidates = folders.InstallRoots
            .Where(root => IsUnder(product, root))
            .Select(root => Path.Combine(folders.LocalAppData, Path.GetRelativePath(root, product)))
            .Append(product);
        return candidates
            .Select(folder => Path.Combine(folder, "User Data", "Local State"))
            .FirstOrDefault(File.Exists);
    }

    static bool IsUnder(string path, string root) =>
        root.Length > 0
            && path.StartsWith(
                Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase);
}
