using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindFinderWebhookEndpointCreate>))]
public sealed class KindFinderWebhookEndpointCreate : OpenStringEnum<KindFinderWebhookEndpointCreate>
{
    private KindFinderWebhookEndpointCreate(string value) : base(value)
    {
    }

    public static readonly KindFinderWebhookEndpointCreate Webhook = new("webhook");

    public static readonly KindFinderWebhookEndpointCreate Slack = new("slack");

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
