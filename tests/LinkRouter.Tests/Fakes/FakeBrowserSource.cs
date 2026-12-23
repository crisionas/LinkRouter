using LinkRouter.Browsers;

namespace LinkRouter.Tests.Fakes;

sealed class FakeBrowserSource(params InstalledBrowser[] browsers) : IInstalledBrowserSource
{
    public IEnumerable<InstalledBrowser> List() => browsers;
}
