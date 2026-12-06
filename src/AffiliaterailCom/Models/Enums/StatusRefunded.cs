using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusRefunded>))]
public sealed class StatusRefunded : OpenStringEnum<StatusRefunded>
{
    private StatusRefunded(string value) : base(value)
    {
    }

    public static readonly StatusRefunded Lead = new("lead");

    public static readonly StatusRefunded Trial = new("trial");

    public static readonly StatusRefunded Active = new("active");

    public static readonly StatusRefunded Cancelled = new("cancelled");

    public static readonly StatusRefunded Refunded = new("refunded");

    public static readonly StatusRefunded Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onLead,
        Func<TResult> onTrial,
        Func<TResult> onActive,
        Func<TResult> onCancelled,
        Func<TResult> onRefunded,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lead => onLead(),
            _ when this == Trial => onTrial(),
            _ when this == Active => onActive(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Refunded => onRefunded(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onLead,
        Action onTrial,
        Action onActive,
        Action onCancelled,
        Action onRefunded,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Lead) onLead();
        else if (this == Trial) onTrial();
        else if (this == Active) onActive();
        else if (this == Cancelled) onCancelled();
        else if (this == Refunded) onRefunded();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
