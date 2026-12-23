using LinkRouter.Browsers;

namespace LinkRouter.Tests;

public sealed class ChromiumProfilesTests : IDisposable
{
    readonly TempDirectory temp = new();

    public void Dispose() => temp.Dispose();

    [Fact]
    public void Read_LocalState_ReturnsFoldersSortedByProfileName()
    {
        // Arrange
        var path = temp.Write("Local State", """
            {
              "profile": {
                "info_cache": {
                  "Default": { "name": "Work" },
                  "Profile 3": { "name": "personal" },
                  "Profile 4": { }
                }
              }
            }
            """);

        // Act
        var profiles = ChromiumProfiles.Read(path);

        // Assert
        profiles.ShouldBe(
        [
            new ProfileEntry("Profile 3", "personal"),
            new ProfileEntry("Profile 4", "Profile 4"),
            new ProfileEntry("Default", "Work"),
        ]);
    }

    [Fact]
    public void Read_ProfileNeverRenamed_ReturnsItsShortcutName()
    {
        // Arrange
        var path = temp.Write("Local State", """
            {
              "profile": {
                "info_cache": {
                  "Default": { "name": "Profile 1", "shortcut_name": "Work", "is_using_default_name": true },
                  "Profile 1": { "name": "Mine", "shortcut_name": "Other", "is_using_default_name": false },
                  "Profile 2": { "name": "Profile 3", "shortcut_name": "", "is_using_default_name": true }
                }
              }
            }
            """);

        // Act
        var profiles = ChromiumProfiles.Read(path);

        // Assert
        profiles.ShouldBe(
        [
            new ProfileEntry("Profile 1", "Mine"),
            new ProfileEntry("Profile 2", "Profile 3"),
            new ProfileEntry("Default", "Work"),
        ]);
    }

    [Theory]
    [InlineData("""{ "browser": { } }""")]
    [InlineData("not json")]
    public void Read_NoProfileList_ReturnsEmpty(string content)
    {
        // Arrange
        var path = temp.Write("Local State", content);

        // Act
        var profiles = ChromiumProfiles.Read(path);

        // Assert
        profiles.ShouldBeEmpty();
    }

    [Fact]
    public void Read_FileMissing_ReturnsEmpty()
    {
        // Act
        var profiles = ChromiumProfiles.Read(temp.File("missing"));

        // Assert
        profiles.ShouldBeEmpty();
    }
}
