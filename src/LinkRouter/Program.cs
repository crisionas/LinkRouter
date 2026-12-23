using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using LinkRouter.Launching;
using LinkRouter.Registration;
using LinkRouter.Settings;
using LinkRouter.UI;
using Microsoft.Extensions.DependencyInjection;

namespace LinkRouter;

static class Program
{
    [STAThread]
    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Last-chance log: a link click has no window to show an error in.")]
    static int Main(string[] args)
    {
        try
        {
            using var services = new ServiceCollection()
                .AddLinkRouter()
                .BuildServiceProvider();
            Run(services, args);
            return 0;
        }
        catch (Exception ex)
        {
            var paths = AppPaths.ForCurrentUser();
            Directory.CreateDirectory(paths.Folder);
            File.AppendAllText(paths.LogFile, $"{DateTime.Now:s} {string.Join(' ', args)}\n{ex}\n\n");
            return 1;
        }
    }

    static void Run(IServiceProvider services, string[] args)
    {
        switch (args)
        {
            case []:
                OpenSettings(services);
                break;
            case ["--register", ..]:
                var registration = services.GetRequiredService<IDefaultBrowserRegistration>();
                registration.Register();
                registration.OpenDefaultAppsSettings();
                break;
            case ["--unregister", ..]:
                services.GetRequiredService<IDefaultBrowserRegistration>().Unregister();
                break;
            case ["--pick", var url, ..]:
                ShowPicker(services, url);
                break;
            case ["--which", var url, ..]:
                var resolution = services.GetRequiredService<LinkOpener>().Resolve(url);
                Console.WriteLine(resolution.Route is { } route
                    ? new Target(route, resolution.Url).Describe()
                    : $"(asks which browser) {resolution.Url}");
                break;
            case [var url, ..]:
                Open(services, url);
                break;
        }
    }

    static void Open(IServiceProvider services, string url)
    {
        var opener = services.GetRequiredService<LinkOpener>();
        var resolution = opener.Resolve(url);
        if (resolution.Route is { } route)
        {
            opener.Launch(new Target(route, resolution.Url));
        }
        else
        {
            ShowPicker(services, resolution.Url);
        }
    }

    // The two windows stay out of Main so a link that a rule handles never loads WPF.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void OpenSettings(IServiceProvider services) =>
        new System.Windows.Application().Run(ActivatorUtilities.CreateInstance<SettingsWindow>(services));

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ShowPicker(IServiceProvider services, string url) =>
        new System.Windows.Application().Run(ActivatorUtilities.CreateInstance<PickerWindow>(services, url));
}
