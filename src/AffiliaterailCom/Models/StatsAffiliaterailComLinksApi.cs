using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record StatsAffiliaterailComLinksApi
{
    [JsonPropertyName("clicks")]
    public required int Clicks { get; init; }

    [JsonPropertyName("referrals")]
    public required int Referrals { get; init; }

    [JsonPropertyName("customers")]
    public required int Customers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
