using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Counts
{
    [JsonPropertyName("enrolled")]
    public required int Enrolled { get; init; }

    [JsonPropertyName("active")]
    public required int Active { get; init; }

    [JsonPropertyName("completed")]
    public required int Completed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
