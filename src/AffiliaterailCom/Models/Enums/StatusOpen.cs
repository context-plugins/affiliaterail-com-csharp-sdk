using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusOpen>))]
public sealed class StatusOpen : OpenStringEnum<StatusOpen>
{
    private StatusOpen(string value) : base(value)
    {
    }

    public static readonly StatusOpen Open = new("open");

    public static readonly StatusOpen Reviewing = new("reviewing");

    public static readonly StatusOpen Resolved = new("resolved");

    public static readonly StatusOpen Dismissed = new("dismissed");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onReviewing,
        Func<TResult> onResolved,
        Func<TResult> onDismissed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Reviewing => onReviewing(),
            _ when this == Resolved => onResolved(),
            _ when this == Dismissed => onDismissed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen,
        Action onReviewing,
        Action onResolved,
        Action onDismissed,
        Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Reviewing) onReviewing();
        else if (this == Resolved) onResolved();
        else if (this == Dismissed) onDismissed();
        else otherwise(Value);
    }
}
