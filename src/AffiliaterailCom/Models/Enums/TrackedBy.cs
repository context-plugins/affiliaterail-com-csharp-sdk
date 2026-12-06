using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TrackedBy>))]
public sealed class TrackedBy : OpenStringEnum<TrackedBy>
{
    private TrackedBy(string value) : base(value)
    {
    }

    public static readonly TrackedBy Link = new("link");

    public static readonly TrackedBy Coupon = new("coupon");

    public static readonly TrackedBy Manual = new("manual");

    public static readonly TrackedBy Api = new("api");

    public TResult Match<TResult>(Func<TResult> onLink,
        Func<TResult> onCoupon,
        Func<TResult> onManual,
        Func<TResult> onApi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Link => onLink(),
            _ when this == Coupon => onCoupon(),
            _ when this == Manual => onManual(),
            _ when this == Api => onApi(),
            _ => otherwise(Value)
        };

    public void Match(Action onLink, Action onCoupon, Action onManual, Action onApi, Action<string> otherwise)
    {
        if (this == Link) onLink();
        else if (this == Coupon) onCoupon();
        else if (this == Manual) onManual();
        else if (this == Api) onApi();
        else otherwise(Value);
    }
}
