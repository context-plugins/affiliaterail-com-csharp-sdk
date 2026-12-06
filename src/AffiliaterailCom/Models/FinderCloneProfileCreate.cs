using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCloneProfileCreate
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// Links to creators you already rate, one per item: a website, a YouTube channel, an Instagram or TikTok profile, a newsletter or a podcast. A bare <c>@name</c> is refused, because it could be anyone on three platforms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seeds")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Seeds { get; init; }

    /// <summary>
    /// Or pick them from your own prospects. Ten creators at most, pasted and picked together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prospect_ids")]
    [MaxLength(10)]
    public IReadOnlyList<string>? ProspectIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderCloneProfileCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrandId.ValueEquals(other.BrandId)
            && Seeds.ValueEquals(other.Seeds)
            && ProspectIds.ValueEquals(other.ProspectIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrandId);
        hash.AddValue(Seeds);
        hash.AddValue(ProspectIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
