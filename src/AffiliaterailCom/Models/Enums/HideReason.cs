using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<HideReason>))]
public sealed class HideReason : OpenStringEnum<HideReason>
{
    private HideReason(string value) : base(value)
    {
    }

    public static readonly HideReason SellsOwnProduct = new("sells_own_product");

    public static readonly HideReason WrongAudience = new("wrong_audience");

    public static readonly HideReason TooSmall = new("too_small");

    public static readonly HideReason TooBig = new("too_big");

    public static readonly HideReason NotMyTopic = new("not_my_topic");

    public static readonly HideReason Other = new("other");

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
