using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TriggerAffiliaterailComMessagingApi>))]
public sealed class TriggerAffiliaterailComMessagingApi : OpenStringEnum<TriggerAffiliaterailComMessagingApi>
{
    private TriggerAffiliaterailComMessagingApi(string value) : base(value)
    {
    }

    public static readonly TriggerAffiliaterailComMessagingApi Approved = new("approved");

    public static readonly TriggerAffiliaterailComMessagingApi Idle = new("idle");

    public static readonly TriggerAffiliaterailComMessagingApi FirstCommission = new("first_commission");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onIdle,
        Func<TResult> onFirstCommission,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Idle => onIdle(),
            _ when this == FirstCommission => onFirstCommission(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onIdle, Action onFirstCommission, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Idle) onIdle();
        else if (this == FirstCommission) onFirstCommission();
        else otherwise(Value);
    }
}
