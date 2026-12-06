using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// What we know about whether the address takes mail: <c>verified</c> (the mail server accepted it), <c>catch_all</c> (the server accepts every address, so it may still bounce), <c>mx_ok</c> (not checked itself, but its domain has a mail server), <c>unchecked</c> (nothing checked, or the check timed out) or <c>invalid</c>. Null when nothing was found.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Deliverability>))]
public sealed class Deliverability : OpenStringEnum<Deliverability>
{
    private Deliverability(string value) : base(value)
    {
    }

    public static readonly Deliverability Verified = new("verified");

    public static readonly Deliverability CatchAll = new("catch_all");

    public static readonly Deliverability MxOk = new("mx_ok");

    public static readonly Deliverability Unchecked = new("unchecked");

    public static readonly Deliverability Invalid = new("invalid");

    public TResult Match<TResult>(Func<TResult> onVerified,
        Func<TResult> onCatchAll,
        Func<TResult> onMxOk,
        Func<TResult> onUnchecked,
        Func<TResult> onInvalid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ when this == CatchAll => onCatchAll(),
            _ when this == MxOk => onMxOk(),
            _ when this == Unchecked => onUnchecked(),
            _ when this == Invalid => onInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified,
        Action onCatchAll,
        Action onMxOk,
        Action onUnchecked,
        Action onInvalid,
        Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else if (this == CatchAll) onCatchAll();
        else if (this == MxOk) onMxOk();
        else if (this == Unchecked) onUnchecked();
        else if (this == Invalid) onInvalid();
        else otherwise(Value);
    }
}
