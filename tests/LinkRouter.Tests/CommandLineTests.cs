using LinkRouter.Launching;

namespace LinkRouter.Tests;

public class CommandLineTests
{
    [Theory]
    [InlineData(null, new string[0])]
    [InlineData("   ", new string[0])]
    [InlineData("--new-window  --kiosk", new[] { "--new-window", "--kiosk" })]
    [InlineData("--user-data-dir=\"C:\\My Data\" -x", new[] { "--user-data-dir=C:\\My Data", "-x" })]
    public void Split_Text_ReturnsArguments(string? text, string[] expected)
    {
        // Act
        var parts = CommandLine.Split(text);

        // Assert
        parts.ShouldBe(expected);
    }
}
