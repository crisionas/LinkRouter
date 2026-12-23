using LinkRouter.Browsers;
using LinkRouter.Routing;
using LinkRouter.Tests.Fakes;

namespace LinkRouter.Tests;

public sealed class BrowserCatalogTests : IDisposable
{
    const string ChromiumLocalState = """{ "profile": { "info_cache": { "Profile 1": { "name": "Work" } } } }""";

    readonly TempDirectory temp = new();

    public void Dispose() => temp.Dispose();

    [Fact]
    public void Detect_ChromiumBrowserInProgramFiles_ListsProfilesFromLocalAppData()
    {
        // Arrange
        var exe = temp.Write(@"Program Files\Vendor\Browser\Application\browser.exe", "");
        temp.Write(@"Local\Vendor\Browser\User Data\Local State", ChromiumLocalState);
        var catalog = CatalogOf(new InstalledBrowser("Browser", exe));

        // Act
        var profiles = catalog.Detect();

        // Assert
        var route = new Route(exe, "Profile 1", BrowserKind.Chromium);
        profiles.ShouldBe([new BrowserProfile("Browser — Work", route)]);
    }

    [Fact]
    public void Detect_ChromiumProfileWithBadgedIcon_ReturnsTheIconPath()
    {
        // Arrange
        var exe = temp.Write(@"Portable\Browser\Application\browser.exe", "");
        temp.Write(@"Portable\Browser\User Data\Local State", ChromiumLocalState);
        var icon = temp.Write(@"Portable\Browser\User Data\Profile 1\Browser Profile.ico", "");
        var catalog = CatalogOf(new InstalledBrowser("Browser", exe));

        // Act
        var profiles = catalog.Detect();

        // Assert
        profiles.Single().IconPath.ShouldBe(icon);
    }

    [Fact]
    public void Detect_ChromiumBrowserWithUserDataNextToIt_ListsProfiles()
    {
        // Arrange
        var exe = temp.Write(@"Portable\Browser\Application\browser.exe", "");
        temp.Write(@"Portable\Browser\User Data\Local State", ChromiumLocalState);
        var catalog = CatalogOf(new InstalledBrowser("Browser", exe));

        // Act
        var profiles = catalog.Detect();

        // Assert
        var route = new Route(exe, "Profile 1", BrowserKind.Chromium);
        profiles.ShouldBe([new BrowserProfile("Browser — Work", route)]);
    }

    [Fact]
    public void Detect_Firefox_ListsProfilesFromProfilesIni()
    {
        // Arrange
        var exe = temp.Write(@"Program Files\Mozilla Firefox\firefox.exe", "");
        temp.Write(@"Roaming\Mozilla\Firefox\profiles.ini", "[Profile0]\nName=work\n");
        var catalog = CatalogOf(new InstalledBrowser("Mozilla Firefox", exe));

        // Act
        var profiles = catalog.Detect();

        // Assert
        var route = new Route(exe, "work", BrowserKind.Firefox);
        profiles.ShouldBe([new BrowserProfile("Mozilla Firefox — work", route)]);
    }

    [Fact]
    public void Detect_BrowserWithoutKnownProfiles_ListsItOnceWithoutProfile()
    {
        // Arrange
        var exe = temp.Write(@"Program Files\Other\launcher.exe", "");
        var catalog = CatalogOf(new InstalledBrowser("Other", exe));

        // Act
        var profiles = catalog.Detect();

        // Assert
        profiles.ShouldBe([new BrowserProfile("Other", new Route(exe, Profile: null, BrowserKind.Other))]);
    }

    [Fact]
    public void Detect_SameBrowserListedTwice_ListsItOnceSortedByName()
    {
        // Arrange
        var first = temp.Write(@"Program Files\B\b.exe", "");
        var second = temp.Write(@"Program Files\A\a.exe", "");
        var catalog = CatalogOf(
            new InstalledBrowser("B", first),
            new InstalledBrowser("B again", first.ToUpperInvariant()),
            new InstalledBrowser("A", second));

        // Act
        var labels = catalog
            .Detect()
            .Select(p => p.Label)
            .ToList();

        // Assert
        labels.ShouldBe(["A", "B"]);
    }

    [Fact]
    public void Detect_InternetExplorer_LeavesItOut()
    {
        // Arrange
        var ie = temp.Write(@"Program Files\Internet Explorer\IEXPLORE.EXE", "");
        var catalog = CatalogOf(new InstalledBrowser("Internet Explorer", ie));

        // Act
        var profiles = catalog.Detect();

        // Assert
        profiles.ShouldBeEmpty();
    }

    BrowserCatalog CatalogOf(params InstalledBrowser[] browsers)
    {
        var folders = new BrowserFolders(temp.File("Local"), temp.File("Roaming"), [temp.File("Program Files")]);
        return new BrowserCatalog(new FakeBrowserSource(browsers), folders);
    }
}
