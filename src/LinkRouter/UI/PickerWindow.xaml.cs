using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LinkRouter.Browsers;
using LinkRouter.Desktop;
using LinkRouter.Launching;
using LinkRouter.Routing;
using LinkRouter.Settings;

namespace LinkRouter.UI;

sealed partial class PickerWindow : Window
{
    readonly ISettingsStore settings;
    readonly LinkOpener opener;
    readonly string url;
    bool picked;

    public PickerWindow(ISettingsStore settings, IBrowserCatalog catalog, LinkOpener opener, string url)
    {
        this.settings = settings;
        this.opener = opener;
        this.url = url;
        InitializeComponent();
        var config = settings.Load();
        Themes.Apply(this, config.Theme);

        var detected = catalog
            .Detect()
            .Select(BrowserOption.For);
        var added = (config.Browsers ?? [])
            .Select(r => BrowserOption.For(BrowserOption.Describe(r), r));
        Choices.ItemsSource = detected
            .Concat(added)
            .Select((option, i) => new PickerChoice(i < 9 ? (i + 1).ToString(CultureInfo.InvariantCulture) : "", option))
            .ToList();
        Choices.SelectedIndex = 0;
        HostText.Text = Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.Host : url;
        UrlText.Text = url;
        Loaded += (_, _) => ShowAtCursor();
        Deactivated += (_, _) => CloseUnlessPicked();
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        var index = e.Key switch
        {
            >= Key.D1 and <= Key.D9 => e.Key - Key.D1,
            >= Key.NumPad1 and <= Key.NumPad9 => e.Key - Key.NumPad1,
            Key.Enter => Choices.SelectedIndex,
            _ => -1,
        };
        if (e.Key == Key.Escape)
        {
            Close();
        }
        else if (index >= 0 && index < Choices.Items.Count)
        {
            e.Handled = true;
            Pick((PickerChoice)Choices.Items[index]);
        }
    }

    void ShowAtCursor()
    {
        _ = NativeMethods.GetCursorPos(out var cursor);
        var monitor = NativeMethods.MonitorFromPoint(cursor, NativeMethods.MonitorDefaultToNearest);
        var info = new MonitorInfo(Marshal.SizeOf<MonitorInfo>(), default, default, 0);
        _ = NativeMethods.GetMonitorInfo(monitor, ref info);
        var fromDevice = PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;
        var point = fromDevice.Transform(new Point(cursor.X, cursor.Y));
        var workTopLeft = fromDevice.Transform(new Point(info.Work.Left, info.Work.Top));
        var workBottomRight = fromDevice.Transform(new Point(info.Work.Right, info.Work.Bottom));
        var right = Math.Max(workBottomRight.X - ActualWidth, workTopLeft.X);
        var bottom = Math.Max(workBottomRight.Y - ActualHeight, workTopLeft.Y);
        Left = Math.Clamp(point.X - 40, workTopLeft.X, right);
        Top = Math.Clamp(point.Y - 40, workTopLeft.Y, bottom);
        Activate();
        (Choices.ItemContainerGenerator.ContainerFromIndex(0) as ListBoxItem)?.Focus();
    }

    void OnChoiceClicked(object sender, MouseButtonEventArgs e)
    {
        if (Choices.SelectedItem is PickerChoice choice)
        {
            Pick(choice);
        }
    }

    void Pick(PickerChoice choice)
    {
        picked = true;
        var route = choice.Option.Route;
        opener.Launch(new Target(route, url));
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) && Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            var config = settings.Load();
            settings.Save(config with { Rules = [.. config.Rules, new Rule(uri.Host, route, MatchOn.Host)] });
        }

        Close();
    }

    void CloseUnlessPicked()
    {
        if (!picked)
        {
            Close();
        }
    }
}
