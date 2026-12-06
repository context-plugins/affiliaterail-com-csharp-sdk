using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Models;

public record ConditionRuleBranch
{
    [JsonPropertyName("all")]
    public required IReadOnlyList<ConditionRuleBranchAnyOf> All
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionRuleBranch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return All.ValueEquals(other.All)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(All);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
