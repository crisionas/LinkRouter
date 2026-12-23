using LinkRouter.Browsers;

namespace LinkRouter.Tests;

public sealed class FirefoxProfilesTests : IDisposable
{
    readonly TempDirectory temp = new();

    public void Dispose() => temp.Dispose();

    [Fact]
    public void Read_ProfilesIni_ReturnsProfileNamesSortedAndSkipsOtherSections()
    {
        // Arrange
        var path = temp.Write("profiles.ini", """
            [Install308046B0AF4A39CB]
            Default=Profiles/a.default-release

            [Profile1]
            Name=work
            IsRelative=1
            Path=Profiles/b.work

            [Profile0]
            Name=Default
            Path=Profiles/a.default-release

            [General]
            Name=not a profile
            """);

        // Act
        var profiles = FirefoxProfiles.Read(path);

        // Assert
        profiles.ShouldBe([new ProfileEntry("Default", "Default"), new ProfileEntry("work", "work")]);
    }

    [Fact]
    public void Read_FileMissing_ReturnsEmpty()
    {
        // Act
        var profiles = FirefoxProfiles.Read(temp.File("missing.ini"));

        // Assert
        profiles.ShouldBeEmpty();
    }
}
