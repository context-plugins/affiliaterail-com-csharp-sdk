using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>unverified</c> covers catch-all domains too
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Verification>))]
public sealed class Verification : OpenStringEnum<Verification>
{
    private Verification(string value) : base(value)
    {
    }

    public static readonly Verification Verified = new("verified");

    public static readonly Verification Unverified = new("unverified");

    public TResult Match<TResult>(Func<TResult> onVerified,
        Func<TResult> onUnverified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ when this == Unverified => onUnverified(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified, Action onUnverified, Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else if (this == Unverified) onUnverified();
        else otherwise(Value);
    }
}
