using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderExclusionCreate
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// Affiliates you already work with, so Discover never offers them. A YouTube <c>@handle</c> is counted as <c>unresolved</c>: send the channel id.
    /// </summary>
    [JsonPropertyName("entries")]
    [MinLength(1)]
    [MaxLength(5000)]
    public required IReadOnlyList<Entry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderExclusionCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrandId.ValueEquals(other.BrandId)
            && Entries.ValueEquals(other.Entries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrandId);
        hash.AddValue(Entries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
