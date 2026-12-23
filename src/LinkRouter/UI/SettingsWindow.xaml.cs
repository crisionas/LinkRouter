using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using LinkRouter.Browsers;
using LinkRouter.Registration;
using LinkRouter.Routing;
using LinkRouter.Settings;
using Microsoft.Win32;

namespace LinkRouter.UI;

sealed partial class SettingsWindow : Window
{
    readonly ISettingsStore settings;
    readonly IBrowserCatalog catalog;
    readonly IDefaultBrowserRegistration registration;
    readonly AppPaths paths;
    readonly ObservableCollection<BrowserItem> browsers = [];
    readonly DispatcherTimer saveTimer = new() { Interval = TimeSpan.FromMilliseconds(400) };
    readonly DispatcherTimer scanStatusTimer = new() { Interval = TimeSpan.FromSeconds(3) };
    readonly bool ready;
    AppTheme theme;
    RuleItem? focusNext;

    public SettingsWindow(
        ISettingsStore settings,
        IBrowserCatalog catalog,
        IDefaultBrowserRegistration registration,
        AppPaths paths)
    {
        this.settings = settings;
        this.catalog = catalog;
        this.registration = registration;
        this.paths = paths;
        InitializeComponent();
        Resources["MatchOnOptions"] = MatchOnOption.All;
        saveTimer.Tick += (_, _) => Save();
        scanStatusTimer.Tick += OnScanStatusExpired;

        var config = settings.Load();
        theme = config.Theme;
        Themes.Apply(this, theme);
        foreach (var profile in catalog.Detect())
        {
            AddBrowser(BrowserOption.For(profile));
        }

        foreach (var route in config.Browsers ?? [])
        {
            AddBrowser(BrowserOption.For(BrowserOption.Describe(route), route, added: true));
        }

        foreach (var rule in config.Rules)
        {
            var browser = BrowserFor(rule.Target);
            if (browser.HasNoRules)
            {
                browser.TakeOptions(rule.Target);
            }

            browser.Rules.Add(new RuleItem(rule));
        }

        if (config.Default is { } fallback)
        {
            var browser = BrowserFor(fallback);
            browser.IsDefault = true;
            if (browser.HasNoRules)
            {
                browser.TakeOptions(fallback);
            }
        }

        BrowserList.ItemsSource = browsers;
        ThemeBox.SelectedIndex = (int)theme;
        CleanLinksBox.IsChecked = config.CleanLinks;
        SettingsPath.Text = paths.SettingsFile;
        if (browsers.Count > 0)
        {
            BrowserList.SelectedIndex = 0;
        }
        else
        {
            GeneralList.SelectedIndex = 0;
        }

        ready = true;
    }

    // The user may come back from the Windows default apps page, have switched the Windows theme,
    // or have added or removed a browser or profile.
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        RefreshDefaultStatus();
        Themes.Apply(this, theme);
        if (ready)
        {
            RefreshBrowsers();
        }
    }

    // A browser or profile that is gone stays listed while it has rules or is the fallback, so they are not lost.
    (int Added, int Removed) RefreshBrowsers()
    {
        var detected = catalog.Detect();
        var found = detected
            .Where(p => browsers.All(b => b.Option.Route != p.Route))
            .ToList();
        foreach (var profile in found)
        {
            AddBrowser(BrowserOption.For(profile));
        }

        var gone = browsers
            .Where(b => !b.Option.Added && !b.IsDefault && b.HasNoRules)
            .Where(b => detected.All(p => p.Route != b.Option.Route))
            .ToList();
        foreach (var browser in gone)
        {
            RemoveBrowser(browser);
        }

        return (found.Count, gone.Count);
    }

    internal static string ScanResult(int added, int removed) =>
        (added, removed) switch
        {
            (0, 0) => "Up to date",
            (_, 0) => $"{added} added",
            (0, _) => $"{removed} removed",
            _ => $"{added} added, {removed} removed",
        };

    protected override void OnClosing(CancelEventArgs e)
    {
        if (saveTimer.IsEnabled)
        {
            Save();
        }

        base.OnClosing(e);
    }

    BrowserItem AddBrowser(BrowserOption option)
    {
        var browser = new BrowserItem(option);
        browser.PropertyChanged += OnBrowserChanged;
        browsers.Add(browser);
        return browser;
    }

    BrowserItem BrowserFor(Route route)
    {
        var plain = route with { Private = false, ExtraArguments = null };
        return browsers.FirstOrDefault(b => b.Option.Route == plain)
            ?? AddBrowser(BrowserOption.For(BrowserOption.Describe(plain), plain));
    }

    void OnBrowserChanged(object? sender, PropertyChangedEventArgs e)
    {
        var becameDefault = string.Equals(e.PropertyName, nameof(BrowserItem.IsDefault), StringComparison.Ordinal)
            && sender is BrowserItem { IsDefault: true };
        if (becameDefault)
        {
            foreach (var other in browsers.Where(b => b != sender))
            {
                other.IsDefault = false;
            }
        }

        Changed();
    }

    void Changed()
    {
        if (!ready)
        {
            return;
        }

        saveTimer.Stop();
        saveTimer.Start();
        RefreshTest();
    }

    bool HasInvalidRule() => browsers.Any(b => b.Rules.Any(r => r.IsInvalid));

    void Save()
    {
        saveTimer.Stop();
        if (!HasInvalidRule())
        {
            settings.Save(Collect());
        }
    }

    Config Collect()
    {
        var rules = browsers
            .SelectMany(b => b.Rules
                .Where(r => !r.IsBlank)
                .Select(r => r.ToRule(b.ToRoute())))
            .ToList();
        var added = browsers
            .Where(b => b.Option.Added)
            .Select(b => b.Option.Route)
            .ToList();
        var fallback = browsers.FirstOrDefault(b => b.IsDefault)?.ToRoute();
        return new Config(fallback, rules, added, CleanLinksBox.IsChecked == true, theme);
    }

    void RefreshTest()
    {
        var text = TestBox.Text.Trim();
        if (text.Length == 0)
        {
            TestResult.Text = "Paste a link to see where it opens.";
            return;
        }

        if (HasInvalidRule())
        {
            TestResult.Text = "Fix the rule with the invalid regular expression first.";
            return;
        }

        var config = Collect();
        var url = config.CleanLinks ? LinkCleaner.Clean(text) : text;
        var rule = Router.FirstMatch(config, url, ClickOrigin.None);
        var target = rule?.Target ?? config.Default;
        var where = target is null ? "LinkRouter asks which browser to use" : $"Opens in {BrowserFor(target).Option.Label}";
        var window = target is { Private: true } ? ", private window" : "";
        var why = rule is null ? "no rule matches" : $"the rule \"{rule.Pattern}\" matches";
        var cleaned = string.Equals(url, text, StringComparison.Ordinal) ? "" : $"\nCleaned link: {url}";
        TestResult.Text = $"{where}{window}: {why}.{cleaned}";
    }

    void RefreshDefaultStatus()
    {
        var isDefault = registration.IsDefault();
        DefaultStatus.Text = isDefault ? "LinkRouter is your default browser" : "LinkRouter is not your default browser";
        DefaultDot.SetResourceReference(Border.BackgroundProperty, isDefault ? "Success" : "Danger");
        MakeDefaultButton.Visibility = isDefault ? Visibility.Collapsed : Visibility.Visible;
    }

    void ShowPage(UIElement page)
    {
        BrowserPage.Visibility = page == BrowserPage ? Visibility.Visible : Visibility.Collapsed;
        GeneralPage.Visibility = page == GeneralPage ? Visibility.Visible : Visibility.Collapsed;
    }

    void OnBrowserSelected(object sender, SelectionChangedEventArgs e)
    {
        if (BrowserList.SelectedItem is BrowserItem browser)
        {
            GeneralList.SelectedIndex = -1;
            BrowserPage.DataContext = browser;
            ShowPage(BrowserPage);
        }
    }

    void OnGeneralSelected(object sender, SelectionChangedEventArgs e)
    {
        if (GeneralList.SelectedIndex == 0)
        {
            BrowserList.SelectedIndex = -1;
            ShowPage(GeneralPage);
        }
    }

    void OnAddRule(object sender, RoutedEventArgs e)
    {
        if (BrowserPage.DataContext is BrowserItem browser)
        {
            focusNext = new RuleItem();
            browser.Rules.Add(focusNext);
        }
    }

    void OnPatternLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox { DataContext: RuleItem rule } box && rule == focusNext)
        {
            focusNext = null;
            box.Focus();
        }
    }

    void OnRemoveRule(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: RuleItem rule } && BrowserPage.DataContext is BrowserItem browser)
        {
            browser.Rules.Remove(rule);
        }
    }

    // Activating the window already rescans, so a click usually finds nothing: say so, or it looks broken.
    void OnScan(object sender, RoutedEventArgs e)
    {
        var (added, removed) = RefreshBrowsers();
        ScanStatus.Text = ScanResult(added, removed);
        var spin = new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(500));
        ScanSpin.BeginAnimation(RotateTransform.AngleProperty, spin);
        scanStatusTimer.Stop();
        scanStatusTimer.Start();
    }

    void OnScanStatusExpired(object? sender, EventArgs e)
    {
        scanStatusTimer.Stop();
        ScanStatus.Text = "";
    }

    void OnSettingChanged(object sender, RoutedEventArgs e) => Changed();

    void OnTestChanged(object sender, TextChangedEventArgs e) => RefreshTest();

    void OnThemeChanged(object sender, SelectionChangedEventArgs e)
    {
        theme = (AppTheme)Math.Max(ThemeBox.SelectedIndex, 0);
        Themes.Apply(this, theme);
        Changed();
    }

    void OnAddBrowser(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Choose a browser", Filter = "Programs (*.exe)|*.exe" };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        var route = new Route(dialog.FileName, Profile: null, BrowserKind.Other);
        var browser = browsers.FirstOrDefault(b => b.Option.Route == route)
            ?? AddBrowser(BrowserOption.For(BrowserOption.Describe(route), route, added: true));
        BrowserList.SelectedItem = browser;
        Changed();
    }

    void OnRemoveBrowser(object sender, RoutedEventArgs e)
    {
        if (BrowserPage.DataContext is BrowserItem browser)
        {
            RemoveBrowser(browser);
            Changed();
        }
    }

    void RemoveBrowser(BrowserItem browser)
    {
        var wasShown = BrowserPage.DataContext == browser && BrowserPage.IsVisible;
        var index = browsers.IndexOf(browser);
        browser.PropertyChanged -= OnBrowserChanged;
        browsers.Remove(browser);
        if (BrowserPage.DataContext == browser)
        {
            BrowserPage.DataContext = null;
        }

        if (!wasShown)
        {
            return;
        }

        if (browsers.Count > 0)
        {
            BrowserList.SelectedIndex = Math.Min(index, browsers.Count - 1);
        }
        else
        {
            GeneralList.SelectedIndex = 0;
        }
    }

    void OnMakeDefault(object sender, RoutedEventArgs e)
    {
        registration.Register();
        registration.OpenDefaultAppsSettings();
    }

    void OnUnregister(object sender, RoutedEventArgs e)
    {
        registration.Unregister();
        RefreshDefaultStatus();
    }

    void OnShowFolder(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(paths.Folder);
        Process.Start("explorer.exe", paths.Folder)?.Dispose();
    }
}
