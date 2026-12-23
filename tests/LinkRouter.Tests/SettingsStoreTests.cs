using LinkRouter.Routing;
using LinkRouter.Settings;
using static LinkRouter.Tests.TestRoutes;

namespace LinkRouter.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    readonly TempDirectory temp = new();

    public void Dispose() => temp.Dispose();

    [Fact]
    public void Load_FileMissing_ReturnsNoDefaultAndNoRules()
    {
        // Arrange
        var store = new SettingsStore(new AppPaths(temp.Path));

        // Act
        var config = store.Load();

        // Assert
        config.Default.ShouldBeNull();
        config.Rules.ShouldBeEmpty();
    }

    [Fact]
    public void Load_AfterSaveIntoMissingFolder_ReturnsSavedSettings()
    {
        // Arrange
        var paths = new AppPaths(temp.File("new-folder"));
        var store = new SettingsStore(paths);
        var saved = new Config(
            Personal,
            [new Rule("acme", FirefoxWork), new Rule("regex:^https://x", Portable)],
            Theme: AppTheme.Dark);
        store.Save(saved);

        // Act
        var loaded = store.Load();

        // Assert
        loaded.ShouldBeEquivalentTo(saved);
        File.Exists(paths.SettingsFile + ".tmp").ShouldBeFalse();
    }

    [Fact]
    public void Save_SettingsWithEmptyValues_LeavesThemOutOfTheFile()
    {
        // Arrange
        var paths = new AppPaths(temp.Path);
        var store = new SettingsStore(paths);
        var saved = new Config(Default: null, [new Rule("acme", new Route("chrome.exe", Profile: null, BrowserKind.Chromium))]);

        // Act
        store.Save(saved);

        // Assert
        File.ReadAllText(paths.SettingsFile).ShouldNotContain("null");
        store.Load().ShouldBeEquivalentTo(saved);
    }

    [Fact]
    public void Load_FileSavedBeforeNewOptions_UsesTheirDefaults()
    {
        // Arrange
        var paths = new AppPaths(temp.Path);
        const string Legacy = """
            {"Default":null,"Rules":[{"Pattern":"acme","Target":{"BrowserPath":"chrome.exe","Profile":null,"Kind":"Chromium"}}]}
            """;
        File.WriteAllText(paths.SettingsFile, Legacy);

        // Act
        var config = new SettingsStore(paths).Load();

        // Assert
        config.CleanLinks.ShouldBeTrue();
        config.Theme.ShouldBe(AppTheme.System);
        var expected = new Rule("acme", new Route("chrome.exe", Profile: null, BrowserKind.Chromium));
        config.Rules.ShouldBe([expected]);
    }
}
