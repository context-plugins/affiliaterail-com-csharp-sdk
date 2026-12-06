using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComCommissionsApi>))]
public sealed class StatusAffiliaterailComCommissionsApi : OpenStringEnum<StatusAffiliaterailComCommissionsApi>
{
    private StatusAffiliaterailComCommissionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComCommissionsApi Pending = new("pending");

    public static readonly StatusAffiliaterailComCommissionsApi Approved = new("approved");

    public static readonly StatusAffiliaterailComCommissionsApi Due = new("due");

    public static readonly StatusAffiliaterailComCommissionsApi Paid = new("paid");

    public static readonly StatusAffiliaterailComCommissionsApi Rejected = new("rejected");

    public static readonly StatusAffiliaterailComCommissionsApi Voided = new("voided");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onApproved,
        Func<TResult> onDue,
        Func<TResult> onPaid,
        Func<TResult> onRejected,
        Func<TResult> onVoided,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Approved => onApproved(),
            _ when this == Due => onDue(),
            _ when this == Paid => onPaid(),
            _ when this == Rejected => onRejected(),
            _ when this == Voided => onVoided(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onApproved,
        Action onDue,
        Action onPaid,
        Action onRejected,
        Action onVoided,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Approved) onApproved();
        else if (this == Due) onDue();
        else if (this == Paid) onPaid();
        else if (this == Rejected) onRejected();
        else if (this == Voided) onVoided();
        else otherwise(Value);
    }
}
