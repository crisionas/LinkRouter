using LinkRouter.Routing;

namespace LinkRouter.Tests;

static class TestRoutes
{
    public static readonly Route Personal = new("chrome.exe", "Default", BrowserKind.Chromium);
    public static readonly Route Work = new("chrome.exe", "Profile 2", BrowserKind.Chromium);
    public static readonly Route Edge = new("msedge.exe", Profile: null, BrowserKind.Chromium);
    public static readonly Route FirefoxWork = new("firefox.exe", "work", BrowserKind.Firefox);
    public static readonly Route Portable = new("browser.exe", Profile: null, BrowserKind.Other);
}
