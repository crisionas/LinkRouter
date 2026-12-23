using LinkRouter.Routing;

namespace LinkRouter.Browsers;

// IconPath is the badged icon a Chromium browser keeps for a profile: its logo with the profile picture.
record BrowserProfile(string Label, Route Route, string? IconPath = null);
