using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCampaignCreate
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    [JsonPropertyName("name")]
    [StringLength(80, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One of your connected inboxes, from <c>GET /settings</c>
    /// </summary>
    [JsonPropertyName("inbox_id")]
    [RegularExpression("^(sample_)?fin_")]
    public required string InboxId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Who to email: a list. Leave out for everyone saved and not yet contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list_id")]
    [RegularExpression("^(sample_)?fls_")]
    public string? ListId { get; init; }

    /// <summary>
    /// Who to email: a segment, as it matches when the campaign is checked. Send <c>list_id</c> or <c>segment_id</c>, not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_id")]
    [RegularExpression("^(sample_)?fseg_")]
    public string? SegmentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
