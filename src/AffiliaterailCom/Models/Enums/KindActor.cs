using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindActor>))]
public sealed class KindActor : OpenStringEnum<KindActor>
{
    private KindActor(string value) : base(value)
    {
    }

    public static readonly KindActor Member = new("member");

    public static readonly KindActor System = new("system");

    public TResult Match<TResult>(Func<TResult> onMember, Func<TResult> onSystem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Member => onMember(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onMember, Action onSystem, Action<string> otherwise)
    {
        if (this == Member) onMember();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
