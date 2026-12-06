using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderMetric
{
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("value")]
    public required double? Value { get; init; }

    [JsonPropertyName("band")]
    public required string? Band { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
