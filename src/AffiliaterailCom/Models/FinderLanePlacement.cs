using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderLanePlacement
{
    /// <summary>
    /// A lane of the card's current stage, or null for the stage's main column
    /// </summary>
    [JsonPropertyName("lane_id")]
    [RegularExpression("^(sample_)?fpln_")]
    public required string? LaneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
