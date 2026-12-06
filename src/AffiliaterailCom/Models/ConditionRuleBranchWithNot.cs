using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Models;

public record ConditionRuleBranchWithNot
{
    /// <summary>
    /// A comparison <c>{ field, op, value }</c> or a group <c>{ all: [...] }</c>, <c>{ any: [...] }</c>, <c>{ not: ... }</c>. Numeric ranges are inclusive.
    /// </summary>
    [JsonPropertyName("not")]
    public required ConditionRuleBranchAnyOf Not
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
