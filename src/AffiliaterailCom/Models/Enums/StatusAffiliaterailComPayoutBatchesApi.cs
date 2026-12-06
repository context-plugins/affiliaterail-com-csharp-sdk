using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComPayoutBatchesApi>))]
public sealed class StatusAffiliaterailComPayoutBatchesApi : OpenStringEnum<StatusAffiliaterailComPayoutBatchesApi>
{
    private StatusAffiliaterailComPayoutBatchesApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComPayoutBatchesApi Pending = new("pending");

    public static readonly StatusAffiliaterailComPayoutBatchesApi NotEligible = new("not_eligible");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onNotEligible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == NotEligible => onNotEligible(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onNotEligible, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == NotEligible) onNotEligible();
        else otherwise(Value);
    }
}
