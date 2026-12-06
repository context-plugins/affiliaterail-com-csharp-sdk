using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderDealVersion
{
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    [JsonPropertyName("terms")]
    public required FinderDealTerms? Terms { get; init; }

    [JsonPropertyName("terms_summary")]
    public required string? TermsSummary { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
