using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderStageChange
{
    /// <summary>
    /// <c>activated</c> can't be set by hand: agree the terms and add them to AffiliateRail in the app.
    /// </summary>
    [JsonPropertyName("stage")]
    public required StageFinderStageChange Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required for <c>declined</c> and <c>on_hold</c>: a reason key from the app's list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    [MaxLength(40)]
    public string? Reason { get; init; }

    /// <summary>
    /// Drop the card into this lane of the new stage. Leave out for the stage's main column.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lane_id")]
    [RegularExpression("^(sample_)?fpln_")]
    public string? LaneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
