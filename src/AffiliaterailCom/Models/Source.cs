using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Source
{
    [JsonPropertyName("kind")]
    public required KindSource Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("list_id")]
    public required string? ListId { get; init; }

    [JsonPropertyName("stage")]
    public required string? Stage { get; init; }

    /// <summary>
    /// The segment the campaign was picked from, when <c>kind</c> is <c>segment</c>
    /// </summary>
    [JsonPropertyName("segment_id")]
    public required string? SegmentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
