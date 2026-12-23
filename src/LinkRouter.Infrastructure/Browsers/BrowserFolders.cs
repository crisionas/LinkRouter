namespace LinkRouter.Browsers;

record BrowserFolders(string LocalAppData, string RoamingAppData, IReadOnlyList<string> InstallRoots)
{
    public static BrowserFolders ForCurrentUser()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string[] roots =
        [
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            local,
        ];
        return new BrowserFolders(local, roaming, roots);
    }
}
