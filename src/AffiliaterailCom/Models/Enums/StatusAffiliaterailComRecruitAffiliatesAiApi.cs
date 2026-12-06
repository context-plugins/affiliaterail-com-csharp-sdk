using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>saved</c> terms can change. <c>agreed</c> and <c>activated</c> are frozen.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComRecruitAffiliatesAiApi>))]
public sealed class StatusAffiliaterailComRecruitAffiliatesAiApi : OpenStringEnum<StatusAffiliaterailComRecruitAffiliatesAiApi>
{
    private StatusAffiliaterailComRecruitAffiliatesAiApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComRecruitAffiliatesAiApi Saved = new("saved");

    public static readonly StatusAffiliaterailComRecruitAffiliatesAiApi Agreed = new("agreed");

    public static readonly StatusAffiliaterailComRecruitAffiliatesAiApi Activated = new("activated");

    public TResult Match<TResult>(Func<TResult> onSaved,
        Func<TResult> onAgreed,
        Func<TResult> onActivated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saved => onSaved(),
            _ when this == Agreed => onAgreed(),
            _ when this == Activated => onActivated(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaved, Action onAgreed, Action onActivated, Action<string> otherwise)
    {
        if (this == Saved) onSaved();
        else if (this == Agreed) onAgreed();
        else if (this == Activated) onActivated();
        else otherwise(Value);
    }
}
