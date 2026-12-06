using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReasonDoNotContact>))]
public sealed class ReasonDoNotContact : OpenStringEnum<ReasonDoNotContact>
{
    private ReasonDoNotContact(string value) : base(value)
    {
    }

    public static readonly ReasonDoNotContact AskedNotTo = new("asked_not_to");

    public static readonly ReasonDoNotContact BadExperience = new("bad_experience");

    public static readonly ReasonDoNotContact PartnerConflict = new("partner_conflict");

    public static readonly ReasonDoNotContact Legal = new("legal");

    public static readonly ReasonDoNotContact Other = new("other");

    public TResult Match<TResult>(Func<TResult> onAskedNotTo,
        Func<TResult> onBadExperience,
        Func<TResult> onPartnerConflict,
        Func<TResult> onLegal,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AskedNotTo => onAskedNotTo(),
            _ when this == BadExperience => onBadExperience(),
            _ when this == PartnerConflict => onPartnerConflict(),
            _ when this == Legal => onLegal(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onAskedNotTo,
        Action onBadExperience,
        Action onPartnerConflict,
        Action onLegal,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == AskedNotTo) onAskedNotTo();
        else if (this == BadExperience) onBadExperience();
        else if (this == PartnerConflict) onPartnerConflict();
        else if (this == Legal) onLegal();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
