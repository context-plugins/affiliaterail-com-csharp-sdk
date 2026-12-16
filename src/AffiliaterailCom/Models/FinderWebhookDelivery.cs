using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderWebhookDelivery
{
    /// <summary>
    /// Prefixed id (<c>fwd_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fwd_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_webhook_delivery";

    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [JsonPropertyName("endpoint_id")]
    [RegularExpression("^(sample_)?fwe_")]
    public required string EndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComRecruitAffiliatesWebhooksApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    /// <summary>
    /// The delivery this one replays, if it's a replay
    /// </summary>
    [JsonPropertyName("replay_of")]
    public required string? ReplayOf { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// What was sent. The signature headers are worked out with the secrets live now.
    /// </summary>
    [JsonPropertyName("request")]
    public required RequestModel Request
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What came back. Nulls before the first try.
    /// </summary>
    [JsonPropertyName("response")]
    public required ResponseModel Response
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
