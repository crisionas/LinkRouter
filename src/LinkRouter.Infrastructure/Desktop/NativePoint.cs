using System.Runtime.InteropServices;

namespace LinkRouter.Desktop;

[StructLayout(LayoutKind.Sequential)]
record struct NativePoint(int X, int Y);
