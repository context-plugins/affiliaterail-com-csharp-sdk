using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindAffiliaterailComRecruitAffiliatesAiApi>))]
public sealed class KindAffiliaterailComRecruitAffiliatesAiApi : OpenStringEnum<KindAffiliaterailComRecruitAffiliatesAiApi>
{
    private KindAffiliaterailComRecruitAffiliatesAiApi(string value) : base(value)
    {
    }

    public static readonly KindAffiliaterailComRecruitAffiliatesAiApi Email = new("email");

    public static readonly KindAffiliaterailComRecruitAffiliatesAiApi Domain = new("domain");

    public static readonly KindAffiliaterailComRecruitAffiliatesAiApi YoutubeChannel = new("youtube_channel");

    public TResult Match<TResult>(Func<TResult> onEmail,
        Func<TResult> onDomain,
        Func<TResult> onYoutubeChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == Domain => onDomain(),
            _ when this == YoutubeChannel => onYoutubeChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail, Action onDomain, Action onYoutubeChannel, Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == Domain) onDomain();
        else if (this == YoutubeChannel) onYoutubeChannel();
        else otherwise(Value);
    }
}
