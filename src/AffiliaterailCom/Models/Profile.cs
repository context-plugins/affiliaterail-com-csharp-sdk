using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

/// <summary>
/// The profile to search on, edited or as <c>clone-profile</c> wrote it. Leave it out and the creators are read again first, which costs nothing.
/// </summary>
public record Profile
{
    /// <summary>
    /// Two to six things they make content about, in the words a viewer would search. Each one becomes a website and a YouTube search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topics")]
    [MaxLength(6)]
    public IReadOnlyList<string>? Topics { get; init; }

    /// <summary>
    /// Who watches or reads them, in one line
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    [MaxLength(200)]
    public string? Audience { get; init; }

    /// <summary>
    /// Reviews, tutorials, comparisons and so on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formats")]
    [MaxLength(5)]
    public IReadOnlyList<string>? Formats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platforms")]
    public IReadOnlyList<Platform>? Platforms { get; init; }

    /// <summary>
    /// Brands they already promote. The search also looks for others who promote them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brands")]
    [MaxLength(8)]
    public IReadOnlyList<Brand>? Brands { get; init; }

    /// <summary>
    /// nano is under 10k followers, micro 10k to 100k, mid 100k to 1m, macro over 1m
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size_band")]
    public SizeBand? SizeBand { get; init; }

    /// <summary>
    /// Two-letter language code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    [StringLength(2, MinimumLength = 2)]
    public string? Language { get; init; }

    /// <summary>
    /// Without the #. Each one becomes an Instagram and TikTok search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtags")]
    [MaxLength(5)]
    public IReadOnlyList<string>? Hashtags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Profile? other)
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
