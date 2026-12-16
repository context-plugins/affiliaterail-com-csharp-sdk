using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record InboundSigning
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "inbound_signing";

    [JsonPropertyName("key_id")]
    public required string KeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
