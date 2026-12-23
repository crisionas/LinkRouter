using LinkRouter.Routing;

namespace LinkRouter.Settings;

interface ISettingsStore
{
    Config Load();

    void Save(Config config);
}
