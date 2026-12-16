using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderThreadMessage
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_message";

    [JsonPropertyName("direction")]
    public required Direction Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How an inbound message was read: <c>positive</c>, <c>question</c>, <c>bounce</c>, <c>out_of_office</c> and so on. Null for what you sent.
    /// </summary>
    [JsonPropertyName("kind")]
    public required string? Kind { get; init; }

    [JsonPropertyName("subject")]
    public required string? Subject { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("occurred_at")]
    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// True once the 30-day expiry has removed the content. The row stays so the timeline is honest.
    /// </summary>
    [JsonPropertyName("expired")]
    public required bool Expired { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
