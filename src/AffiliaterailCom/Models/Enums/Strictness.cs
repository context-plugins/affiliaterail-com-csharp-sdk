using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>boost</c> ranks target countries higher; <c>hide</c> leaves known other countries out of Discover
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strictness>))]
public sealed class Strictness : OpenStringEnum<Strictness>
{
    private Strictness(string value) : base(value)
    {
    }

    public static readonly Strictness Boost = new("boost");

    public static readonly Strictness Hide = new("hide");

    public TResult Match<TResult>(Func<TResult> onBoost, Func<TResult> onHide, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Boost => onBoost(),
            _ when this == Hide => onHide(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoost, Action onHide, Action<string> otherwise)
    {
        if (this == Boost) onBoost();
        else if (this == Hide) onHide();
        else otherwise(Value);
    }
}
