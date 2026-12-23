using LinkRouter.UI;

namespace LinkRouter.Tests;

public class ScanResultTests
{
    [Theory]
    [InlineData(0, 0, "Up to date")]
    [InlineData(2, 0, "2 added")]
    [InlineData(0, 1, "1 removed")]
    [InlineData(2, 1, "2 added, 1 removed")]
    public void ScanResult_Counts_DescribesTheChange(int added, int removed, string expected)
    {
        // Act
        var text = SettingsWindow.ScanResult(added, removed);

        // Assert
        text.ShouldBe(expected);
    }
}
