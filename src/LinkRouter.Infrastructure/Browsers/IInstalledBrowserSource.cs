namespace LinkRouter.Browsers;

interface IInstalledBrowserSource
{
    IEnumerable<InstalledBrowser> List();
}
