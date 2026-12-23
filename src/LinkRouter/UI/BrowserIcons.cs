using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LinkRouter.Desktop;

namespace LinkRouter.UI;

static class BrowserIcons
{
    static readonly Dictionary<string, ImageSource?> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static ImageSource? For(string executable)
    {
        if (!Cache.TryGetValue(executable, out var icon))
        {
            icon = Load(executable);
            Cache[executable] = icon;
        }

        return icon;
    }

    public static ImageSource? FromFile(string iconFile)
    {
        if (!Cache.TryGetValue(iconFile, out var icon))
        {
            icon = LoadFile(iconFile);
            Cache[iconFile] = icon;
        }

        return icon;
    }

    // An .ico holds several sizes; take the smallest that still looks sharp at 36 px on a high-DPI screen.
    static BitmapFrame? LoadFile(string iconFile)
    {
        try
        {
            using var stream = File.OpenRead(iconFile);
            var frames = BitmapDecoder
                .Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad)
                .Frames
                .OrderBy(f => f.PixelWidth)
                .ToList();
            var frame = frames.Find(f => f.PixelWidth >= 64) ?? frames.LastOrDefault();
            frame?.Freeze();
            return frame;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException
            or FileFormatException)
        {
            return null;
        }
    }

    static BitmapSource? Load(string executable)
    {
        if (NativeMethods.ExtractIconEx(executable, 0, out var handle, 0, 1) == 0 || handle == 0)
        {
            return null;
        }

        try
        {
            var image = Imaging.CreateBitmapSourceFromHIcon(handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            image.Freeze();
            return image;
        }
        finally
        {
            _ = NativeMethods.DestroyIcon(handle);
        }
    }
}
