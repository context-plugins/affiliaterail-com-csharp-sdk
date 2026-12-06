using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Fit>))]
public sealed class Fit : OpenStringEnum<Fit>
{
    private Fit(string value) : base(value)
    {
    }

    public static readonly Fit Strong = new("strong");

    public static readonly Fit Good = new("good");

    public static readonly Fit Possible = new("possible");

    public static readonly Fit Weak = new("weak");

    public TResult Match<TResult>(Func<TResult> onStrong,
        Func<TResult> onGood,
        Func<TResult> onPossible,
        Func<TResult> onWeak,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Strong => onStrong(),
            _ when this == Good => onGood(),
            _ when this == Possible => onPossible(),
            _ when this == Weak => onWeak(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrong, Action onGood, Action onPossible, Action onWeak, Action<string> otherwise)
    {
        if (this == Strong) onStrong();
        else if (this == Good) onGood();
        else if (this == Possible) onPossible();
        else if (this == Weak) onWeak();
        else otherwise(Value);
    }
}
