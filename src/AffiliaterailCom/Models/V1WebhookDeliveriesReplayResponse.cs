using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record V1WebhookDeliveriesReplayResponse
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "webhook_replay";

    /// <summary>
    /// The new pending delivery
    /// </summary>
    [JsonPropertyName("delivery_id")]
    public required string DeliveryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("replay_of")]
    public required string ReplayOf
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
