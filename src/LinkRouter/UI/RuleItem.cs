using LinkRouter.Routing;

namespace LinkRouter.UI;

sealed class RuleItem : Observable
{
    string pattern;
    MatchOn on;

    public RuleItem(Rule rule)
    {
        pattern = rule.Pattern;
        on = rule.On;
    }

    public RuleItem()
    {
        pattern = "";
    }

    public string Pattern
    {
        get => pattern;
        set => Set(ref pattern, value, nameof(Pattern), nameof(IsInvalid));
    }

    public MatchOn On
    {
        get => on;
        set => Set(ref on, value, nameof(On));
    }

    public bool IsInvalid => !Router.IsValid(Pattern);

    public bool IsBlank => string.IsNullOrWhiteSpace(Pattern);

    public Rule ToRule(Route target) => new(Pattern.Trim(), target, On);
}
