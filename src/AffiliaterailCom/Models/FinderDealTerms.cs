using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderDealTerms
{
    [JsonPropertyName("rate")]
    public required FinderDealRate Rate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("duration")]
    public required Duration Duration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Step-ups by customers referred. At most 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tiers")]
    [MaxLength(5)]
    public IReadOnlyList<Tier>? Tiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bonus_note")]
    [MaxLength(500)]
    public string? BonusNote { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gifting_note")]
    [MaxLength(500)]
    public string? GiftingNote { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderDealTerms? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rate.ValueEquals(other.Rate)
            && Duration.ValueEquals(other.Duration)
            && Tiers.ValueEquals(other.Tiers)
            && BonusNote.ValueEquals(other.BonusNote)
            && GiftingNote.ValueEquals(other.GiftingNote)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rate);
        hash.AddValue(Duration);
        hash.AddValue(Tiers);
        hash.AddValue(BonusNote);
        hash.AddValue(GiftingNote);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
