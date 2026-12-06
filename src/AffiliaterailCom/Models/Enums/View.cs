using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Default <c>discover</c>: matches scoring 60 and over, not saved-away, not hidden
/// </summary>
[JsonConverter(typeof(StringEnumConverter<View>))]
public sealed class View : OpenStringEnum<View>
{
    private View(string value) : base(value)
    {
    }

    public static readonly View Discover = new("discover");

    public static readonly View Possible = new("possible");

    public static readonly View Saved = new("saved");

    public static readonly View Deals = new("deals");

    public static readonly View Hidden = new("hidden");

    public static readonly View Existing = new("existing");

    public static readonly View Customers = new("customers");

    public TResult Match<TResult>(Func<TResult> onDiscover,
        Func<TResult> onPossible,
        Func<TResult> onSaved,
        Func<TResult> onDeals,
        Func<TResult> onHidden,
        Func<TResult> onExisting,
        Func<TResult> onCustomers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Discover => onDiscover(),
            _ when this == Possible => onPossible(),
            _ when this == Saved => onSaved(),
            _ when this == Deals => onDeals(),
            _ when this == Hidden => onHidden(),
            _ when this == Existing => onExisting(),
            _ when this == Customers => onCustomers(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscover,
        Action onPossible,
        Action onSaved,
        Action onDeals,
        Action onHidden,
        Action onExisting,
        Action onCustomers,
        Action<string> otherwise)
    {
        if (this == Discover) onDiscover();
        else if (this == Possible) onPossible();
        else if (this == Saved) onSaved();
        else if (this == Deals) onDeals();
        else if (this == Hidden) onHidden();
        else if (this == Existing) onExisting();
        else if (this == Customers) onCustomers();
        else otherwise(Value);
    }
}
