namespace LinkRouter.Routing;

record Rule(string Pattern, Route Target, MatchOn On = MatchOn.Url);
