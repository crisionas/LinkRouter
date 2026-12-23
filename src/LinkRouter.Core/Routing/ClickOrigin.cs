namespace LinkRouter.Routing;

record ClickOrigin(string? App, string? WindowTitle, bool ShiftDown)
{
    public static ClickOrigin None { get; } = new(App: null, WindowTitle: null, ShiftDown: false);
}
