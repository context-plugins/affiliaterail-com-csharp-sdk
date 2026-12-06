using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>commission_created</c> when the sale produced a commission; <c>sale_recorded</c> when we accepted the sale and paid nobody (see <c>warnings</c> for why)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivityOutcome>))]
public sealed class ActivityOutcome : OpenStringEnum<ActivityOutcome>
{
    private ActivityOutcome(string value) : base(value)
    {
    }

    public static readonly ActivityOutcome CommissionCreated = new("commission_created");

    public static readonly ActivityOutcome SaleRecorded = new("sale_recorded");

    public TResult Match<TResult>(Func<TResult> onCommissionCreated,
        Func<TResult> onSaleRecorded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CommissionCreated => onCommissionCreated(),
            _ when this == SaleRecorded => onSaleRecorded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCommissionCreated, Action onSaleRecorded, Action<string> otherwise)
    {
        if (this == CommissionCreated) onCommissionCreated();
        else if (this == SaleRecorded) onSaleRecorded();
        else otherwise(Value);
    }
}
