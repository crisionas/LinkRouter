using System.Diagnostics;
using LinkRouter.Routing;

namespace LinkRouter.Desktop;

// LinkRouter has no window yet, so the foreground window is still the one the link was clicked in.
sealed class ClickOriginReader : IClickOriginReader
{
    public ClickOrigin Read()
    {
        var shift = NativeMethods.GetAsyncKeyState(NativeMethods.VirtualKeyShift) < 0;
        var window = NativeMethods.GetForegroundWindow();
        return window == 0 ? ClickOrigin.None with { ShiftDown = shift } : new(AppOf(window), TitleOf(window), shift);
    }

    static string? AppOf(nint window)
    {
        _ = NativeMethods.GetWindowThreadProcessId(window, out var id);
        try
        {
            using var process = Process.GetProcessById((int)id);
            return process.ProcessName;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    static string TitleOf(nint window)
    {
        var buffer = new char[512];
        var length = NativeMethods.GetWindowText(window, buffer, buffer.Length);
        return new string(buffer, 0, length);
    }
}
