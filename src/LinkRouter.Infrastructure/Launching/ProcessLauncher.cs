using System.Diagnostics;

namespace LinkRouter.Launching;

sealed class ProcessLauncher : IProcessLauncher
{
    public void Start(string fileName, IReadOnlyList<string> arguments) =>
        Process.Start(fileName, arguments).Dispose();
}
