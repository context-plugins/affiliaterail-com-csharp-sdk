using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderWebhookReplay
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_webhook_replay";

    /// <summary>
    /// The new delivery
    /// </summary>
    [JsonPropertyName("delivery_id")]
    [RegularExpression("^(sample_)?fwd_")]
    public required string DeliveryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prefixed id (<c>fwd_…</c>)
    /// </summary>
    [JsonPropertyName("replay_of")]
    [RegularExpression("^(sample_)?fwd_")]
    public required string ReplayOf
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
