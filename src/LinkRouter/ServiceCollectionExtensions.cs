using LinkRouter.Browsers;
using LinkRouter.Desktop;
using LinkRouter.Launching;
using LinkRouter.Registration;
using LinkRouter.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace LinkRouter;

static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLinkRouter(this IServiceCollection services) =>
        services
            .AddSingleton(AppPaths.ForCurrentUser())
            .AddSingleton(BrowserFolders.ForCurrentUser())
            .AddSingleton<ISettingsStore, SettingsStore>()
            .AddSingleton<IInstalledBrowserSource, RegistryBrowserSource>()
            .AddSingleton<IBrowserCatalog, BrowserCatalog>()
            .AddSingleton<IClickOriginReader, ClickOriginReader>()
            .AddSingleton<IProcessLauncher, ProcessLauncher>()
            .AddSingleton<IDefaultBrowserRegistration, DefaultBrowserRegistration>()
            .AddSingleton<LinkOpener>();
}
