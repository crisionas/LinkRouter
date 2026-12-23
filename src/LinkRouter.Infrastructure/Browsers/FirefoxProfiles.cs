namespace LinkRouter.Browsers;

static class FirefoxProfiles
{
    public static List<ProfileEntry> Read(string profilesIniPath)
    {
        try
        {
            var names = new List<string>();
            var inProfile = false;
            foreach (var line in File.ReadLines(profilesIniPath).Select(l => l.Trim()))
            {
                if (line.StartsWith('['))
                {
                    inProfile = line.StartsWith("[Profile", StringComparison.OrdinalIgnoreCase);
                }
                else if (inProfile && line.StartsWith("Name=", StringComparison.Ordinal))
                {
                    names.Add(line["Name=".Length..]);
                }
            }

            return
            [
                .. names
                    .Order(StringComparer.CurrentCultureIgnoreCase)
                    .Select(n => new ProfileEntry(n, n)),
            ];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }
}
