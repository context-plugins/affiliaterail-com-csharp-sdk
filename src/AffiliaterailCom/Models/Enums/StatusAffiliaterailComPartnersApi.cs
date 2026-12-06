using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Suspend or reinstate. Approval of a pending partner goes through applications.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComPartnersApi>))]
public sealed class StatusAffiliaterailComPartnersApi : OpenStringEnum<StatusAffiliaterailComPartnersApi>
{
    private StatusAffiliaterailComPartnersApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComPartnersApi Active = new("active");

    public static readonly StatusAffiliaterailComPartnersApi Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onSuspended, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onSuspended, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
