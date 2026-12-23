using LinkRouter.Browsers;

namespace LinkRouter.Tests;

public class ShellCommandTests
{
    [Theory]
    [InlineData(@"""C:\Program Files\Browser\browser.exe""", @"C:\Program Files\Browser\browser.exe")]
    [InlineData(@"""C:\Program Files\Browser\browser.exe"" -osint -url ""%1""", @"C:\Program Files\Browser\browser.exe")]
    [InlineData(@"C:\Browsers\browser.exe --flag", @"C:\Browsers\browser.exe")]
    [InlineData("", null)]
    [InlineData(@"""", null)]
    public void ExecutableOf_RegistryCommand_ReturnsProgramPath(string command, string? expected)
    {
        // Act
        var exe = ShellCommand.ExecutableOf(command);

        // Assert
        exe.ShouldBe(expected);
    }
}
