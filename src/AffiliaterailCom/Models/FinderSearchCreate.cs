using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderSearchCreate
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// <c>topic</c>: who writes about a subject. <c>competitor</c>: who promotes a competitor. <c>lookalike</c>: YouTube channels like one you name.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeFinderSearchCreate Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The topic (3 to 80 characters), the competitor's domain or YouTube handle, or a YouTube channel, handle or video link
    /// </summary>
    [JsonPropertyName("seed")]
    [StringLength(300, MinimumLength = 1)]
    public required string Seed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 3166-1 alpha-2. Required for <c>topic</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public string? Country { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
