namespace LinkRouter.Routing;

record Config(
    Route? Default,
    List<Rule> Rules,
    List<Route>? Browsers = null,
    bool CleanLinks = true,
    AppTheme Theme = AppTheme.System);
