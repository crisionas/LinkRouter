using System.Text.Json;
using LinkRouter.Routing;

namespace LinkRouter.Settings;

sealed class SettingsStore(AppPaths paths) : ISettingsStore
{
    public Config Load()
    {
        if (!File.Exists(paths.SettingsFile))
        {
            return new Config(Default: null, []);
        }

        using var file = File.OpenRead(paths.SettingsFile);
        return JsonSerializer.Deserialize(file, ConfigJsonContext.Default.Config)!;
    }

    public void Save(Config config)
    {
        Directory.CreateDirectory(paths.Folder);
        var temp = paths.SettingsFile + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(config, ConfigJsonContext.Default.Config));
        // Replace in one step so a link clicked mid-save never reads a half-written file.
        File.Move(temp, paths.SettingsFile, overwrite: true);
    }
}
