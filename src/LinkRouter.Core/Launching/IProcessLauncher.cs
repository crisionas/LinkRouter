namespace LinkRouter.Launching;

interface IProcessLauncher
{
    void Start(string fileName, IReadOnlyList<string> arguments);
}
