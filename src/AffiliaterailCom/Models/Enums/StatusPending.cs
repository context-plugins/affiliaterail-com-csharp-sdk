using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusPending>))]
public sealed class StatusPending : OpenStringEnum<StatusPending>
{
    private StatusPending(string value) : base(value)
    {
    }

    public static readonly StatusPending Pending = new("pending");

    public static readonly StatusPending Active = new("active");

    public static readonly StatusPending Declined = new("declined");

    public static readonly StatusPending Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onDeclined,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Declined => onDeclined(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onDeclined,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Declined) onDeclined();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
