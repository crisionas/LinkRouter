using LinkRouter.Launching;

namespace LinkRouter.Tests.Fakes;

sealed class RecordingLauncher : IProcessLauncher
{
    public List<string> Commands { get; } = [];

    public void Start(string fileName, IReadOnlyList<string> arguments) =>
        Commands.Add($"{fileName} {string.Join(' ', arguments)}");
}
