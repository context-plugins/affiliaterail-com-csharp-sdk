using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderCloneProfileBody
{
    /// <summary>
    /// Two to six things they make content about, in the words a viewer would search. Each one becomes a website and a YouTube search.
    /// </summary>
    [JsonPropertyName("topics")]
    [MaxLength(6)]
    public required IReadOnlyList<string> Topics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Who watches or reads them, in one line
    /// </summary>
    [JsonPropertyName("audience")]
    [MaxLength(200)]
    public required string Audience
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reviews, tutorials, comparisons and so on
    /// </summary>
    [JsonPropertyName("formats")]
    [MaxLength(5)]
    public required IReadOnlyList<string> Formats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("platforms")]
    public required IReadOnlyList<Platform> Platforms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Brands they already promote. The search also looks for others who promote them.
    /// </summary>
    [JsonPropertyName("brands")]
    [MaxLength(8)]
    public required IReadOnlyList<Brand> Brands
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// nano is under 10k followers, micro 10k to 100k, mid 100k to 1m, macro over 1m
    /// </summary>
    [JsonPropertyName("size_band")]
    public required SizeBand SizeBand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Two-letter language code
    /// </summary>
    [JsonPropertyName("language")]
    [StringLength(2, MinimumLength = 2)]
    public required string Language
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Without the #. Each one becomes an Instagram and TikTok search.
    /// </summary>
    [JsonPropertyName("hashtags")]
    [MaxLength(5)]
    public required IReadOnlyList<string> Hashtags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderCloneProfileBody? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Topics.ValueEquals(other.Topics)
            && Audience.ValueEquals(other.Audience)
            && Formats.ValueEquals(other.Formats)
            && Platforms.ValueEquals(other.Platforms)
            && Brands.ValueEquals(other.Brands)
            && SizeBand.ValueEquals(other.SizeBand)
            && Language.ValueEquals(other.Language)
            && Hashtags.ValueEquals(other.Hashtags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Topics);
        hash.AddValue(Audience);
        hash.AddValue(Formats);
        hash.AddValue(Platforms);
        hash.AddValue(Brands);
        hash.AddValue(SizeBand);
        hash.AddValue(Language);
        hash.AddValue(Hashtags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
