using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SizePreference>))]
public sealed class SizePreference : OpenStringEnum<SizePreference>
{
    private SizePreference(string value) : base(value)
    {
    }

    public static readonly SizePreference Any = new("any");

    public static readonly SizePreference Small = new("small");

    public static readonly SizePreference Medium = new("medium");

    public static readonly SizePreference Large = new("large");

    public TResult Match<TResult>(Func<TResult> onAny,
        Func<TResult> onSmall,
        Func<TResult> onMedium,
        Func<TResult> onLarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Any => onAny(),
            _ when this == Small => onSmall(),
            _ when this == Medium => onMedium(),
            _ when this == Large => onLarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAny, Action onSmall, Action onMedium, Action onLarge, Action<string> otherwise)
    {
        if (this == Any) onAny();
        else if (this == Small) onSmall();
        else if (this == Medium) onMedium();
        else if (this == Large) onLarge();
        else otherwise(Value);
    }
}
