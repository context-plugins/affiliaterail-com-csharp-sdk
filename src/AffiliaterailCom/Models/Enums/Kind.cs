using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed class Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind Referral = new("referral");

    public static readonly Kind Reward = new("reward");

    public static readonly Kind Clawback = new("clawback");

    public TResult Match<TResult>(Func<TResult> onReferral,
        Func<TResult> onReward,
        Func<TResult> onClawback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Referral => onReferral(),
            _ when this == Reward => onReward(),
            _ when this == Clawback => onClawback(),
            _ => otherwise(Value)
        };

    public void Match(Action onReferral, Action onReward, Action onClawback, Action<string> otherwise)
    {
        if (this == Referral) onReferral();
        else if (this == Reward) onReward();
        else if (this == Clawback) onClawback();
        else otherwise(Value);
    }
}
