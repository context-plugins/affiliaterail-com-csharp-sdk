using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComCommissionRulesApi>))]
public sealed class StatusAffiliaterailComCommissionRulesApi : OpenStringEnum<StatusAffiliaterailComCommissionRulesApi>
{
    private StatusAffiliaterailComCommissionRulesApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComCommissionRulesApi Active = new("active");

    public static readonly StatusAffiliaterailComCommissionRulesApi Inactive = new("inactive");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
