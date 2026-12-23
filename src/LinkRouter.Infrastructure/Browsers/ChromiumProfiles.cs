using System.Text.Json;

namespace LinkRouter.Browsers;

static class ChromiumProfiles
{
    public static List<ProfileEntry> Read(string localStatePath)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllBytes(localStatePath));
            return doc.RootElement.TryGetProperty("profile", out var profile)
                && profile.TryGetProperty("info_cache", out var cache)
                    ?
                    [
                        .. cache
                            .EnumerateObject()
                            .Select(e => new ProfileEntry(e.Name, NameOf(e)))
                            .OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase),
                    ]
                    : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return [];
        }
    }

    // Edge keeps "Profile 1" as the name of a profile never renamed, but shows its shortcut name ("Work").
    static string NameOf(JsonProperty folder)
    {
        var info = folder.Value;
        var isDefault = info.TryGetProperty("is_using_default_name", out var flag) && flag.ValueKind == JsonValueKind.True;
        return isDefault && TextOf(info, "shortcut_name") is { Length: > 0 } shortcut
            ? shortcut
            : TextOf(info, "name") ?? folder.Name;
    }

    static string? TextOf(JsonElement info, string property) =>
        info.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
