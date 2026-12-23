using System.Windows;
using System.Windows.Interop;
using LinkRouter.Desktop;
using LinkRouter.Routing;
using Microsoft.Win32;

namespace LinkRouter.UI;

static class Themes
{
    // The palette is the window's first merged dictionary; styles reach it through DynamicResource.
    public static void Apply(Window window, AppTheme theme)
    {
        var dark = theme == AppTheme.Dark || (theme == AppTheme.System && SystemIsDark());
        var palette = new Uri($"/LinkRouter;component/UI/{(dark ? "Dark" : "Light")}.xaml", UriKind.Relative);
        var dictionaries = window.Resources.MergedDictionaries;
        if (dictionaries[0].Source != palette)
        {
            dictionaries[0] = new ResourceDictionary { Source = palette };
        }

        var handle = new WindowInteropHelper(window).Handle;
        if (handle == 0)
        {
            window.SourceInitialized += (_, _) => DarkTitleBar(new WindowInteropHelper(window).Handle, dark);
        }
        else
        {
            DarkTitleBar(handle, dark);
        }
    }

    static bool SystemIsDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("AppsUseLightTheme") is 0;
    }

    static void DarkTitleBar(nint handle, bool dark)
    {
        var value = dark ? 1 : 0;
        _ = NativeMethods.DwmSetWindowAttribute(handle, NativeMethods.DwmUseImmersiveDarkMode, ref value, sizeof(int));
    }
}
