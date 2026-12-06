using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// Why they're not a fit. Some reasons also tune the brand's settings; <c>effects</c> in the answer says which.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason SellsOwnProduct = new("sells_own_product");

    public static readonly Reason WrongAudience = new("wrong_audience");

    public static readonly Reason TooSmall = new("too_small");

    public static readonly Reason TooBig = new("too_big");

    public static readonly Reason NotMyTopic = new("not_my_topic");

    public static readonly Reason Other = new("other");

    public TResult Match<TResult>(Func<TResult> onSellsOwnProduct,
        Func<TResult> onWrongAudience,
        Func<TResult> onTooSmall,
        Func<TResult> onTooBig,
        Func<TResult> onNotMyTopic,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SellsOwnProduct => onSellsOwnProduct(),
            _ when this == WrongAudience => onWrongAudience(),
            _ when this == TooSmall => onTooSmall(),
            _ when this == TooBig => onTooBig(),
            _ when this == NotMyTopic => onNotMyTopic(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onSellsOwnProduct,
        Action onWrongAudience,
        Action onTooSmall,
        Action onTooBig,
        Action onNotMyTopic,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == SellsOwnProduct) onSellsOwnProduct();
        else if (this == WrongAudience) onWrongAudience();
        else if (this == TooSmall) onTooSmall();
        else if (this == TooBig) onTooBig();
        else if (this == NotMyTopic) onNotMyTopic();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
