using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Default <c>saved</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViewGetV1FinderSaved>))]
public sealed class ViewGetV1FinderSaved : OpenStringEnum<ViewGetV1FinderSaved>
{
    private ViewGetV1FinderSaved(string value) : base(value)
    {
    }

    public static readonly ViewGetV1FinderSaved Saved = new("saved");

    public static readonly ViewGetV1FinderSaved Deals = new("deals");

    public static readonly ViewGetV1FinderSaved Hidden = new("hidden");

    public TResult Match<TResult>(Func<TResult> onSaved,
        Func<TResult> onDeals,
        Func<TResult> onHidden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saved => onSaved(),
            _ when this == Deals => onDeals(),
            _ when this == Hidden => onHidden(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaved, Action onDeals, Action onHidden, Action<string> otherwise)
    {
        if (this == Saved) onSaved();
        else if (this == Deals) onDeals();
        else if (this == Hidden) onHidden();
        else otherwise(Value);
    }
}
