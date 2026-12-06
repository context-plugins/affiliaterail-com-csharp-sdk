using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Verdict>))]
public sealed class Verdict : OpenStringEnum<Verdict>
{
    private Verdict(string value) : base(value)
    {
    }

    public static readonly Verdict Recommended = new("recommended");

    public static readonly Verdict YesButExpensive = new("yes_but_expensive");

    public static readonly Verdict Overpriced = new("overpriced");

    public static readonly Verdict MaybeLater = new("maybe_later");

    public static readonly Verdict NotRecommended = new("not_recommended");

    public TResult Match<TResult>(Func<TResult> onRecommended,
        Func<TResult> onYesButExpensive,
        Func<TResult> onOverpriced,
        Func<TResult> onMaybeLater,
        Func<TResult> onNotRecommended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Recommended => onRecommended(),
            _ when this == YesButExpensive => onYesButExpensive(),
            _ when this == Overpriced => onOverpriced(),
            _ when this == MaybeLater => onMaybeLater(),
            _ when this == NotRecommended => onNotRecommended(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecommended,
        Action onYesButExpensive,
        Action onOverpriced,
        Action onMaybeLater,
        Action onNotRecommended,
        Action<string> otherwise)
    {
        if (this == Recommended) onRecommended();
        else if (this == YesButExpensive) onYesButExpensive();
        else if (this == Overpriced) onOverpriced();
        else if (this == MaybeLater) onMaybeLater();
        else if (this == NotRecommended) onNotRecommended();
        else otherwise(Value);
    }
}
