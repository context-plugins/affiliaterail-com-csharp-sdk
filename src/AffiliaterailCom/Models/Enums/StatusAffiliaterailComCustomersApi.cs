using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComCustomersApi>))]
public sealed class StatusAffiliaterailComCustomersApi : OpenStringEnum<StatusAffiliaterailComCustomersApi>
{
    private StatusAffiliaterailComCustomersApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComCustomersApi Lead = new("lead");

    public static readonly StatusAffiliaterailComCustomersApi Trial = new("trial");

    public static readonly StatusAffiliaterailComCustomersApi Active = new("active");

    public static readonly StatusAffiliaterailComCustomersApi Cancelled = new("cancelled");

    public static readonly StatusAffiliaterailComCustomersApi Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onLead,
        Func<TResult> onTrial,
        Func<TResult> onActive,
        Func<TResult> onCancelled,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lead => onLead(),
            _ when this == Trial => onTrial(),
            _ when this == Active => onActive(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onLead,
        Action onTrial,
        Action onActive,
        Action onCancelled,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Lead) onLead();
        else if (this == Trial) onTrial();
        else if (this == Active) onActive();
        else if (this == Cancelled) onCancelled();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
