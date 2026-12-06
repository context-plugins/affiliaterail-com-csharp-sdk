using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// nano is under 10k followers, micro 10k to 100k, mid 100k to 1m, macro over 1m
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SizeBand>))]
public sealed class SizeBand : OpenStringEnum<SizeBand>
{
    private SizeBand(string value) : base(value)
    {
    }

    public static readonly SizeBand Nano = new("nano");

    public static readonly SizeBand Micro = new("micro");

    public static readonly SizeBand Mid = new("mid");

    public static readonly SizeBand Macro = new("macro");

    public static readonly SizeBand Mixed = new("mixed");

    public static readonly SizeBand Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onNano,
        Func<TResult> onMicro,
        Func<TResult> onMid,
        Func<TResult> onMacro,
        Func<TResult> onMixed,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Nano => onNano(),
            _ when this == Micro => onMicro(),
            _ when this == Mid => onMid(),
            _ when this == Macro => onMacro(),
            _ when this == Mixed => onMixed(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onNano,
        Action onMicro,
        Action onMid,
        Action onMacro,
        Action onMixed,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Nano) onNano();
        else if (this == Micro) onMicro();
        else if (this == Mid) onMid();
        else if (this == Macro) onMacro();
        else if (this == Mixed) onMixed();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
