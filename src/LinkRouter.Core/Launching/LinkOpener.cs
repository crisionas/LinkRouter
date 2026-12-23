using LinkRouter.Desktop;
using LinkRouter.Routing;
using LinkRouter.Settings;

namespace LinkRouter.Launching;

sealed class LinkOpener(ISettingsStore settings, IClickOriginReader origins, IProcessLauncher launcher)
{
    public Resolution Resolve(string url)
    {
        var config = settings.Load();
        var cleaned = config.CleanLinks ? LinkCleaner.Clean(url) : url;
        var origin = origins.Read();
        return new Resolution(cleaned, origin.ShiftDown ? null : Router.Pick(config, cleaned, origin));
    }

    public void Launch(Target target) => launcher.Start(target.Route.BrowserPath, target.Arguments());
}
