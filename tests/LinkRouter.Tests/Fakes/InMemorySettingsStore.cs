using LinkRouter.Routing;
using LinkRouter.Settings;

namespace LinkRouter.Tests.Fakes;

sealed class InMemorySettingsStore(Config config) : ISettingsStore
{
    public Config Load() => config;

    public void Save(Config config) => throw new NotSupportedException();
}
