using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using LinkRouter.Launching;
using LinkRouter.Routing;

namespace LinkRouter.UI;

sealed class BrowserItem : Observable
{
    public BrowserItem(BrowserOption option)
    {
        Option = option;
        Rules.CollectionChanged += OnRulesChanged;
    }

    public BrowserOption Option { get; }

    public ObservableCollection<RuleItem> Rules { get; } = [];

    public bool IsDefault
    {
        get;
        set => Set(ref field, value, nameof(IsDefault), nameof(Summary));
    }

    public bool IsPrivate
    {
        get;
        set => Set(ref field, value, nameof(IsPrivate));
    }

    public string ExtraArguments
    {
        get;
        set => Set(ref field, value, nameof(ExtraArguments));
    } = "";

    public bool CanBePrivate => Target.PrivateFlag(Option.Route) is not null;

    public bool CannotBePrivate => !CanBePrivate;

    public bool HasNoRules => Rules.Count == 0;

    public string Summary
    {
        get
        {
            var rules = Rules.Count switch
            {
                0 => "No rules",
                1 => "1 rule",
                var count => $"{count} rules",
            };
            return IsDefault ? $"{rules} · default" : rules;
        }
    }

    public void TakeOptions(Route route)
    {
        IsPrivate = route.Private;
        ExtraArguments = route.ExtraArguments ?? "";
    }

    public Route ToRoute() => Option.Route with
    {
        Private = IsPrivate && CanBePrivate,
        ExtraArguments = string.IsNullOrWhiteSpace(ExtraArguments) ? null : ExtraArguments.Trim(),
    };

    void OnRulesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        foreach (var rule in e.NewItems?.OfType<RuleItem>() ?? [])
        {
            rule.PropertyChanged += OnRuleChanged;
        }

        Raise(nameof(Rules), nameof(Summary), nameof(HasNoRules));
    }

    void OnRuleChanged(object? sender, PropertyChangedEventArgs e) => Raise(nameof(Rules));
}
