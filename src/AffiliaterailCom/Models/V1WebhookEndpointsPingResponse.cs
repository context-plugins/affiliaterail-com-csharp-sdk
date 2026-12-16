using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record V1WebhookEndpointsPingResponse
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "webhook_ping";

    [JsonPropertyName("delivery_id")]
    public required string DeliveryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
