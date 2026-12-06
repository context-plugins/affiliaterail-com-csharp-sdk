using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCloneSearchCreate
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

    /// <summary>
    /// The profile to search on, edited or as <c>clone-profile</c> wrote it. Leave it out and the creators are read again first, which costs nothing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile")]
    public Profile? Profile { get; init; }

    /// <summary>
    /// ISO 3166-1 alpha-2, like GB or US
    /// </summary>
    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderCloneSearchCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrandId.ValueEquals(other.BrandId)
            && Seeds.ValueEquals(other.Seeds)
            && ProspectIds.ValueEquals(other.ProspectIds)
            && Profile.ValueEquals(other.Profile)
            && Country.ValueEquals(other.Country)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrandId);
        hash.AddValue(Seeds);
        hash.AddValue(ProspectIds);
        hash.AddValue(Profile);
        hash.AddValue(Country);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
