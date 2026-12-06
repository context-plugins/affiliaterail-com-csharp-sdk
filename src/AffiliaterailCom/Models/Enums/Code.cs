using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code NoPartnerAttributed = new("no_partner_attributed");

    public static readonly Code NoCommissionFromRules = new("no_commission_from_rules");

    public static readonly Code FixedRateCurrencyMismatch = new("fixed_rate_currency_mismatch");

    public TResult Match<TResult>(Func<TResult> onNoPartnerAttributed,
        Func<TResult> onNoCommissionFromRules,
        Func<TResult> onFixedRateCurrencyMismatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoPartnerAttributed => onNoPartnerAttributed(),
            _ when this == NoCommissionFromRules => onNoCommissionFromRules(),
            _ when this == FixedRateCurrencyMismatch => onFixedRateCurrencyMismatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoPartnerAttributed,
        Action onNoCommissionFromRules,
        Action onFixedRateCurrencyMismatch,
        Action<string> otherwise)
    {
        if (this == NoPartnerAttributed) onNoPartnerAttributed();
        else if (this == NoCommissionFromRules) onNoCommissionFromRules();
        else if (this == FixedRateCurrencyMismatch) onFixedRateCurrencyMismatch();
        else otherwise(Value);
    }
}
