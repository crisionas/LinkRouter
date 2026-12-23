namespace LinkRouter.Browsers;

interface IBrowserCatalog
{
    IReadOnlyList<BrowserProfile> Detect();
}
