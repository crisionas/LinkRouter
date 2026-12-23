namespace LinkRouter.Settings;

record AppPaths(string Folder)
{
    public string SettingsFile => Path.Combine(Folder, "settings.json");

    public string LogFile => Path.Combine(Folder, "linkrouter.log");

    public static AppPaths ForCurrentUser()
    {
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return new AppPaths(Path.Combine(roaming, "LinkRouter"));
    }
}
