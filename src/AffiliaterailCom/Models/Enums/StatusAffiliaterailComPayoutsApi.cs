using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComPayoutsApi>))]
public sealed class StatusAffiliaterailComPayoutsApi : OpenStringEnum<StatusAffiliaterailComPayoutsApi>
{
    private StatusAffiliaterailComPayoutsApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComPayoutsApi NotEligible = new("not_eligible");

    public static readonly StatusAffiliaterailComPayoutsApi Pending = new("pending");

    public static readonly StatusAffiliaterailComPayoutsApi Processing = new("processing");

    public static readonly StatusAffiliaterailComPayoutsApi Paid = new("paid");

    public static readonly StatusAffiliaterailComPayoutsApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onNotEligible,
        Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onPaid,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotEligible => onNotEligible(),
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Paid => onPaid(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotEligible,
        Action onPending,
        Action onProcessing,
        Action onPaid,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == NotEligible) onNotEligible();
        else if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Paid) onPaid();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
