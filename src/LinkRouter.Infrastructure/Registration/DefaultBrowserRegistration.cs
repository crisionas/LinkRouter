using System.Diagnostics;
using LinkRouter.Desktop;
using Microsoft.Win32;

namespace LinkRouter.Registration;

sealed class DefaultBrowserRegistration : IDefaultBrowserRegistration
{
    public const string AppName = "LinkRouter";
    const string ProgId = "LinkRouterURL";
    const string ClientKey = $@"Software\Clients\StartMenuInternet\{AppName}";

    public void Register()
    {
        var exe = Environment.ProcessPath;

        using (var progId = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}"))
        {
            progId.SetValue("", "LinkRouter URL");
            progId.SetValue("URL Protocol", "");
            progId.CreateSubKey("DefaultIcon").SetValue("", $"{exe},0");
            progId.CreateSubKey(@"shell\open\command").SetValue("", $"\"{exe}\" \"%1\"");
            using var application = progId.CreateSubKey("Application");
            application.SetValue("ApplicationName", AppName);
            application.SetValue("ApplicationIcon", $"{exe},0");
        }

        using (var client = Registry.CurrentUser.CreateSubKey(ClientKey))
        {
            client.SetValue("", AppName);
            client.CreateSubKey("DefaultIcon").SetValue("", $"{exe},0");
            client.CreateSubKey(@"shell\open\command").SetValue("", $"\"{exe}\"");

            using var caps = client.CreateSubKey("Capabilities");
            caps.SetValue("ApplicationName", AppName);
            caps.SetValue("ApplicationDescription", "Routes links to a browser profile by rules");
            caps.SetValue("ApplicationIcon", $"{exe},0");
            caps.CreateSubKey("Startmenu").SetValue("StartMenuInternet", AppName);
            using var urls = caps.CreateSubKey("URLAssociations");
            urls.SetValue("http", ProgId);
            urls.SetValue("https", ProgId);

            // Windows lists an app as a browser, with a Set default button, only when it also takes web pages.
            using var files = caps.CreateSubKey("FileAssociations");
            files.SetValue(".htm", ProgId);
            files.SetValue(".html", ProgId);
        }

        using var registered = Registry.CurrentUser.CreateSubKey(@"Software\RegisteredApplications");
        registered.SetValue(AppName, $@"{ClientKey}\Capabilities");
        NotifyAssociationsChanged();
    }

    public void Unregister()
    {
        Registry.CurrentUser.DeleteSubKeyTree($@"Software\Classes\{ProgId}", throwOnMissingSubKey: false);
        Registry.CurrentUser.DeleteSubKeyTree(ClientKey, throwOnMissingSubKey: false);
        using var registered = Registry.CurrentUser.OpenSubKey(@"Software\RegisteredApplications", writable: true);
        registered?.DeleteValue(AppName, throwOnMissingValue: false);
        NotifyAssociationsChanged();
    }

    // Settings and Explorer cache the list of browsers until told that associations changed.
    static void NotifyAssociationsChanged() =>
        NativeMethods.SHChangeNotify(NativeMethods.ShellAssociationsChanged, 0, 0, 0);

    // Windows 11 24H2 and later keep the choice in UserChoiceLatest, earlier versions in UserChoice.
    public bool IsDefault()
    {
        const string Https = @"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https";
        using var choice = Registry.CurrentUser.OpenSubKey($@"{Https}\UserChoiceLatest\ProgId")
            ?? Registry.CurrentUser.OpenSubKey($@"{Https}\UserChoice");
        return string.Equals(choice?.GetValue("ProgId") as string, ProgId, StringComparison.Ordinal);
    }

    // Windows 11 lets only the user pick the default browser, so open its page in Settings.
    public void OpenDefaultAppsSettings()
    {
        var settings = new ProcessStartInfo($"ms-settings:defaultapps?registeredAppUser={AppName}")
        {
            UseShellExecute = true,
        };
        Process.Start(settings)?.Dispose();
    }
}
