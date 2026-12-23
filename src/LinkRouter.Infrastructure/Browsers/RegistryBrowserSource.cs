using LinkRouter.Registration;
using Microsoft.Win32;

namespace LinkRouter.Browsers;

// Every installed browser lists itself under StartMenuInternet so Windows can offer it as the default.
sealed class RegistryBrowserSource : IInstalledBrowserSource
{
    static readonly (RegistryKey Hive, string Path)[] Roots =
    [
        (Registry.CurrentUser, @"Software\Clients\StartMenuInternet"),
        (Registry.LocalMachine, @"SOFTWARE\Clients\StartMenuInternet"),
        (Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Clients\StartMenuInternet"),
    ];

    public IEnumerable<InstalledBrowser> List()
    {
        foreach (var (hive, path) in Roots)
        {
            using var clients = hive.OpenSubKey(path);
            if (clients is null)
            {
                continue;
            }

            foreach (var name in clients.GetSubKeyNames())
            {
                using var client = clients.OpenSubKey(name);
                using var command = client?.OpenSubKey(@"shell\open\command");
                var exe = ShellCommand.ExecutableOf(command?.GetValue("") as string);
                if (client is not null && exe is not null && File.Exists(exe) && !IsLinkRouter(name, exe))
                {
                    yield return new InstalledBrowser(client.GetValue("") as string ?? name, exe);
                }
            }
        }
    }

    // Routing a link back to LinkRouter would start it again for ever.
    static bool IsLinkRouter(string name, string exe) =>
        name.Equals(DefaultBrowserRegistration.AppName, StringComparison.OrdinalIgnoreCase)
            || exe.Equals(Environment.ProcessPath, StringComparison.OrdinalIgnoreCase);
}
