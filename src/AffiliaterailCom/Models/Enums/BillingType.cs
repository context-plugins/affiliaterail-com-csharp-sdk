using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BillingType>))]
public sealed class BillingType : OpenStringEnum<BillingType>
{
    private BillingType(string value) : base(value)
    {
    }

    public static readonly BillingType OneTime = new("one_time");

    public static readonly BillingType Subscription = new("subscription");

    public TResult Match<TResult>(Func<TResult> onOneTime,
        Func<TResult> onSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneTime => onOneTime(),
            _ when this == Subscription => onSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneTime, Action onSubscription, Action<string> otherwise)
    {
        if (this == OneTime) onOneTime();
        else if (this == Subscription) onSubscription();
        else otherwise(Value);
    }
}
