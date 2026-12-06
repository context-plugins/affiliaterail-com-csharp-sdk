using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>pending</c> puts the partner in the review queue instead of activating them
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPartnerCreate>))]
public sealed class StatusPartnerCreate : OpenStringEnum<StatusPartnerCreate>
{
    private StatusPartnerCreate(string value) : base(value)
    {
    }

    public static readonly StatusPartnerCreate Active = new("active");

    public static readonly StatusPartnerCreate Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onPending, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPending, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
