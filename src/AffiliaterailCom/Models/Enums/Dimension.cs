using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Dimension>))]
public sealed class Dimension : OpenStringEnum<Dimension>
{
    private Dimension(string value) : base(value)
    {
    }

    public static readonly Dimension Partner = new("partner");

    public static readonly Dimension Link = new("link");

    public static readonly Dimension Product = new("product");

    public static readonly Dimension Group = new("group");

    public static readonly Dimension Tag = new("tag");

    public static readonly Dimension Period = new("period");

    public TResult Match<TResult>(Func<TResult> onPartner,
        Func<TResult> onLink,
        Func<TResult> onProduct,
        Func<TResult> onGroup,
        Func<TResult> onTag,
        Func<TResult> onPeriod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Partner => onPartner(),
            _ when this == Link => onLink(),
            _ when this == Product => onProduct(),
            _ when this == Group => onGroup(),
            _ when this == Tag => onTag(),
            _ when this == Period => onPeriod(),
            _ => otherwise(Value)
        };

    public void Match(Action onPartner,
        Action onLink,
        Action onProduct,
        Action onGroup,
        Action onTag,
        Action onPeriod,
        Action<string> otherwise)
    {
        if (this == Partner) onPartner();
        else if (this == Link) onLink();
        else if (this == Product) onProduct();
        else if (this == Group) onGroup();
        else if (this == Tag) onTag();
        else if (this == Period) onPeriod();
        else otherwise(Value);
    }
}
