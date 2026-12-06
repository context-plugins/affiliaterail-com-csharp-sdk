using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComReferralsApi>))]
public sealed class StatusAffiliaterailComReferralsApi : OpenStringEnum<StatusAffiliaterailComReferralsApi>
{
    private StatusAffiliaterailComReferralsApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComReferralsApi Visit = new("visit");

    public static readonly StatusAffiliaterailComReferralsApi Lead = new("lead");

    public static readonly StatusAffiliaterailComReferralsApi Converted = new("converted");

    public TResult Match<TResult>(Func<TResult> onVisit,
        Func<TResult> onLead,
        Func<TResult> onConverted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Visit => onVisit(),
            _ when this == Lead => onLead(),
            _ when this == Converted => onConverted(),
            _ => otherwise(Value)
        };

    public void Match(Action onVisit, Action onLead, Action onConverted, Action<string> otherwise)
    {
        if (this == Visit) onVisit();
        else if (this == Lead) onLead();
        else if (this == Converted) onConverted();
        else otherwise(Value);
    }
}
