using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCompetitor
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("domain")]
    public required string? Domain { get; init; }

    /// <summary>
    /// How many prospects name this competitor, measured by a scan. Null until one has run.
    /// </summary>
    [JsonPropertyName("count")]
    public required int? Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
