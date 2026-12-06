using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindSource>))]
public sealed class KindSource : OpenStringEnum<KindSource>
{
    private KindSource(string value) : base(value)
    {
    }

    public static readonly KindSource List = new("list");

    public static readonly KindSource Stage = new("stage");

    public static readonly KindSource Segment = new("segment");

    public TResult Match<TResult>(Func<TResult> onList,
        Func<TResult> onStage,
        Func<TResult> onSegment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == List => onList(),
            _ when this == Stage => onStage(),
            _ when this == Segment => onSegment(),
            _ => otherwise(Value)
        };

    public void Match(Action onList, Action onStage, Action onSegment, Action<string> otherwise)
    {
        if (this == List) onList();
        else if (this == Stage) onStage();
        else if (this == Segment) onSegment();
        else otherwise(Value);
    }
}
