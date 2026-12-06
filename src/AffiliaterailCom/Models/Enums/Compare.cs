using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>previous_period</c> (the default) returns the preceding window and the delta in the same response
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Compare>))]
public sealed class Compare : OpenStringEnum<Compare>
{
    private Compare(string value) : base(value)
    {
    }

    public static readonly Compare PreviousPeriod = new("previous_period");

    public static readonly Compare None = new("none");

    public TResult Match<TResult>(Func<TResult> onPreviousPeriod,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreviousPeriod => onPreviousPeriod(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreviousPeriod, Action onNone, Action<string> otherwise)
    {
        if (this == PreviousPeriod) onPreviousPeriod();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
