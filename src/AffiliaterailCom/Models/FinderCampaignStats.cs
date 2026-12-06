using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCampaignStats
{
    [JsonPropertyName("members")]
    public required int Members { get; init; }

    [JsonPropertyName("enrolled")]
    public required int Enrolled { get; init; }

    [JsonPropertyName("sent")]
    public required int Sent { get; init; }

    [JsonPropertyName("replied")]
    public required int Replied { get; init; }

    [JsonPropertyName("bounced")]
    public required int Bounced { get; init; }

    [JsonPropertyName("unsubscribed")]
    public required int Unsubscribed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
