using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>dismissed</c> closes it as a false alarm
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComRiskApi>))]
public sealed class StatusAffiliaterailComRiskApi : OpenStringEnum<StatusAffiliaterailComRiskApi>
{
    private StatusAffiliaterailComRiskApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComRiskApi Resolved = new("resolved");

    public static readonly StatusAffiliaterailComRiskApi Dismissed = new("dismissed");

    public TResult Match<TResult>(Func<TResult> onResolved,
        Func<TResult> onDismissed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resolved => onResolved(),
            _ when this == Dismissed => onDismissed(),
            _ => otherwise(Value)
        };

    public void Match(Action onResolved, Action onDismissed, Action<string> otherwise)
    {
        if (this == Resolved) onResolved();
        else if (this == Dismissed) onDismissed();
        else otherwise(Value);
    }
}
