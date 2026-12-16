using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderWebhookTestResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_webhook_test";

    /// <summary>
    /// Prefixed id (<c>fwd_…</c>)
    /// </summary>
    [JsonPropertyName("delivery_id")]
    [RegularExpression("^(sample_)?fwd_")]
    public required string DeliveryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>delivered</c>, <c>failed</c>, <c>retry</c>, <c>skipped</c> or <c>pending</c>. A test is never retried.
    /// </summary>
    [JsonPropertyName("outcome")]
    public required string Outcome
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("response_status")]
    public required int? ResponseStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
