using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record StatsAffiliaterailComMessagingApi
{
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("queued")]
    public required int Queued { get; init; }

    [JsonPropertyName("sent")]
    public required int Sent { get; init; }

    [JsonPropertyName("failed")]
    public required int Failed { get; init; }

    [JsonPropertyName("opened")]
    public required int Opened { get; init; }

    [JsonPropertyName("skipped")]
    public required int Skipped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
