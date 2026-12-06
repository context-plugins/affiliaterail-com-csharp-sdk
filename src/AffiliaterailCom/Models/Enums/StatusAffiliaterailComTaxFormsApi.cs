using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComTaxFormsApi>))]
public sealed class StatusAffiliaterailComTaxFormsApi : OpenStringEnum<StatusAffiliaterailComTaxFormsApi>
{
    private StatusAffiliaterailComTaxFormsApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComTaxFormsApi NotRequired = new("not_required");

    public static readonly StatusAffiliaterailComTaxFormsApi Required = new("required");

    public static readonly StatusAffiliaterailComTaxFormsApi Submitted = new("submitted");

    public static readonly StatusAffiliaterailComTaxFormsApi Expired = new("expired");

    public static readonly StatusAffiliaterailComTaxFormsApi Superseded = new("superseded");

    public TResult Match<TResult>(Func<TResult> onNotRequired,
        Func<TResult> onRequired,
        Func<TResult> onSubmitted,
        Func<TResult> onExpired,
        Func<TResult> onSuperseded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotRequired => onNotRequired(),
            _ when this == Required => onRequired(),
            _ when this == Submitted => onSubmitted(),
            _ when this == Expired => onExpired(),
            _ when this == Superseded => onSuperseded(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotRequired,
        Action onRequired,
        Action onSubmitted,
        Action onExpired,
        Action onSuperseded,
        Action<string> otherwise)
    {
        if (this == NotRequired) onNotRequired();
        else if (this == Required) onRequired();
        else if (this == Submitted) onSubmitted();
        else if (this == Expired) onExpired();
        else if (this == Superseded) onSuperseded();
        else otherwise(Value);
    }
}
