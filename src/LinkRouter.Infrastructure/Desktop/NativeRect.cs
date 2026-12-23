using System.Runtime.InteropServices;

namespace LinkRouter.Desktop;

[StructLayout(LayoutKind.Sequential)]
record struct NativeRect(int Left, int Top, int Right, int Bottom);
