using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PayoutTerm>))]
public sealed class PayoutTerm : OpenStringEnum<PayoutTerm>
{
    private PayoutTerm(string value) : base(value)
    {
    }

    public static readonly PayoutTerm Net15 = new("net_15");

    public static readonly PayoutTerm Net30 = new("net_30");

    public static readonly PayoutTerm Net60 = new("net_60");

    public TResult Match<TResult>(Func<TResult> onNet15,
        Func<TResult> onNet30,
        Func<TResult> onNet60,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Net15 => onNet15(),
            _ when this == Net30 => onNet30(),
            _ when this == Net60 => onNet60(),
            _ => otherwise(Value)
        };

    public void Match(Action onNet15, Action onNet30, Action onNet60, Action<string> otherwise)
    {
        if (this == Net15) onNet15();
        else if (this == Net30) onNet30();
        else if (this == Net60) onNet60();
        else otherwise(Value);
    }
}
