using System.Runtime.InteropServices;

namespace LinkRouter.Desktop;

[StructLayout(LayoutKind.Sequential)]
record struct MonitorInfo(int Size, NativeRect Monitor, NativeRect Work, uint Flags);
