namespace LinkRouter.Routing;

record Route(
    string BrowserPath,
    string? Profile,
    BrowserKind Kind,
    bool Private = false,
    string? ExtraArguments = null);
