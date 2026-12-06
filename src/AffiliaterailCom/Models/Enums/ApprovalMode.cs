using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ApprovalMode>))]
public sealed class ApprovalMode : OpenStringEnum<ApprovalMode>
{
    private ApprovalMode(string value) : base(value)
    {
    }

    public static readonly ApprovalMode Immediate = new("immediate");

    public static readonly ApprovalMode AfterDays = new("after_days");

    public static readonly ApprovalMode Manual = new("manual");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onAfterDays,
        Func<TResult> onManual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == AfterDays => onAfterDays(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action onAfterDays, Action onManual, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == AfterDays) onAfterDays();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
