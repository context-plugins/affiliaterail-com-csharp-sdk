using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderEvidence
{
    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("content_type")]
    public required string? ContentType { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset? PublishedAt { get; init; }

    [JsonPropertyName("competitors_named")]
    public required IReadOnlyList<string> CompetitorsNamed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("promotes_at")]
    public required string? PromotesAt { get; init; }

    [JsonPropertyName("rank_or_views")]
    public required double? RankOrViews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderEvidence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && Title.ValueEquals(other.Title)
            && ContentType.ValueEquals(other.ContentType)
            && PublishedAt.ValueEquals(other.PublishedAt)
            && CompetitorsNamed.ValueEquals(other.CompetitorsNamed)
            && PromotesAt.ValueEquals(other.PromotesAt)
            && RankOrViews.ValueEquals(other.RankOrViews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(Title);
        hash.AddValue(ContentType);
        hash.AddValue(PublishedAt);
        hash.AddValue(CompetitorsNamed);
        hash.AddValue(PromotesAt);
        hash.AddValue(RankOrViews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
