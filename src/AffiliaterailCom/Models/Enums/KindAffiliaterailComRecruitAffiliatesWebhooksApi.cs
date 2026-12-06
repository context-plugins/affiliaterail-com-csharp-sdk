using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>slack</c> sends a Slack message to a Slack incoming webhook address instead of signed JSON
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KindAffiliaterailComRecruitAffiliatesWebhooksApi>))]
public sealed class KindAffiliaterailComRecruitAffiliatesWebhooksApi : OpenStringEnum<KindAffiliaterailComRecruitAffiliatesWebhooksApi>
{
    private KindAffiliaterailComRecruitAffiliatesWebhooksApi(string value) : base(value)
    {
    }

    public static readonly KindAffiliaterailComRecruitAffiliatesWebhooksApi Webhook = new("webhook");

    public static readonly KindAffiliaterailComRecruitAffiliatesWebhooksApi Slack = new("slack");

    public TResult Match<TResult>(Func<TResult> onWebhook, Func<TResult> onSlack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Webhook => onWebhook(),
            _ when this == Slack => onSlack(),
            _ => otherwise(Value)
        };

    public void Match(Action onWebhook, Action onSlack, Action<string> otherwise)
    {
        if (this == Webhook) onWebhook();
        else if (this == Slack) onSlack();
        else otherwise(Value);
    }
}
