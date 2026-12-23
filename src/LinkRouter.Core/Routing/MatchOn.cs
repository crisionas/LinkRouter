namespace LinkRouter.Routing;

// Url is 0 so rules saved before this existed keep matching the whole link.
enum MatchOn
{
    Url,
    Host,
    Path,
    App,
    WindowTitle,
}
