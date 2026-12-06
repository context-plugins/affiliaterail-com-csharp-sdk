using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeFinderDealRate>))]
public sealed class TypeFinderDealRate : OpenStringEnum<TypeFinderDealRate>
{
    private TypeFinderDealRate(string value) : base(value)
    {
    }

    public static readonly TypeFinderDealRate Percent = new("percent");

    public static readonly TypeFinderDealRate Fixed = new("fixed");

    public TResult Match<TResult>(Func<TResult> onPercent, Func<TResult> onFixed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Percent => onPercent(),
            _ when this == Fixed => onFixed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPercent, Action onFixed, Action<string> otherwise)
    {
        if (this == Percent) onPercent();
        else if (this == Fixed) onFixed();
        else otherwise(Value);
    }
}
