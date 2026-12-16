using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderBrandDetail
{
    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_brand";

    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("language")]
    public required string Language
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("competitors")]
    public required IReadOnlyList<FinderCompetitor> Competitors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("keywords")]
    public required IReadOnlyList<string> Keywords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("hashtags")]
    public required IReadOnlyList<string> Hashtags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("targeting")]
    public required FinderTargeting Targeting
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("onboarding_completed_at")]
    public required DateTimeOffset? OnboardingCompletedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonPropertyName("scans")]
    public required Scans Scans
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderBrandDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && Domain.ValueEquals(other.Domain)
            && Name.ValueEquals(other.Name)
            && Country.ValueEquals(other.Country)
            && Language.ValueEquals(other.Language)
            && Summary.ValueEquals(other.Summary)
            && Competitors.ValueEquals(other.Competitors)
            && Keywords.ValueEquals(other.Keywords)
            && Hashtags.ValueEquals(other.Hashtags)
            && Targeting.ValueEquals(other.Targeting)
            && OnboardingCompletedAt.ValueEquals(other.OnboardingCompletedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Scans.ValueEquals(other.Scans)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(Domain);
        hash.AddValue(Name);
        hash.AddValue(Country);
        hash.AddValue(Language);
        hash.AddValue(Summary);
        hash.AddValue(Competitors);
        hash.AddValue(Keywords);
        hash.AddValue(Hashtags);
        hash.AddValue(Targeting);
        hash.AddValue(OnboardingCompletedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Scans);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
