using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Processor>))]
public sealed class Processor : OpenStringEnum<Processor>
{
    private Processor(string value) : base(value)
    {
    }

    public static readonly Processor Stripe = new("stripe");

    public static readonly Processor Paddle = new("paddle");

    public static readonly Processor Chargebee = new("chargebee");

    public static readonly Processor Manual = new("manual");

    public static readonly Processor Api = new("api");

    public TResult Match<TResult>(Func<TResult> onStripe,
        Func<TResult> onPaddle,
        Func<TResult> onChargebee,
        Func<TResult> onManual,
        Func<TResult> onApi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stripe => onStripe(),
            _ when this == Paddle => onPaddle(),
            _ when this == Chargebee => onChargebee(),
            _ when this == Manual => onManual(),
            _ when this == Api => onApi(),
            _ => otherwise(Value)
        };

    public void Match(Action onStripe,
        Action onPaddle,
        Action onChargebee,
        Action onManual,
        Action onApi,
        Action<string> otherwise)
    {
        if (this == Stripe) onStripe();
        else if (this == Paddle) onPaddle();
        else if (this == Chargebee) onChargebee();
        else if (this == Manual) onManual();
        else if (this == Api) onApi();
        else otherwise(Value);
    }
}
