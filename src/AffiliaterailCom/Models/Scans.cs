using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Scans
{
    [JsonPropertyName("latest")]
    public required FinderScan? Latest { get; init; }

    [JsonPropertyName("active")]
    public required FinderScan? Active { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("next_scan_at")]
    public required DateTimeOffset? NextScanAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
