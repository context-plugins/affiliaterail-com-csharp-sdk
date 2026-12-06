using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Seats
{
    [JsonPropertyName("used")]
    public required int Used { get; init; }

    [JsonPropertyName("members")]
    public required int Members { get; init; }

    [JsonPropertyName("pending")]
    public required int Pending { get; init; }

    [JsonPropertyName("cap")]
    public required int? Cap { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
