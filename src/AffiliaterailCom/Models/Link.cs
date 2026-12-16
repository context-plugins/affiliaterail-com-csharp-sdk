using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Link
{
    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "link";

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string PartnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("param")]
    public required string Param
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("destination_url")]
    public required string DestinationUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination with the tracking parameter applied
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("short_url")]
    public required string? ShortUrl { get; init; }

    [JsonPropertyName("short_slug")]
    public required string? ShortSlug { get; init; }

    [JsonPropertyName("short_domain")]
    public required string? ShortDomain { get; init; }

    [JsonPropertyName("label")]
    public required string? Label { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_override")]
    public JsonElement? RateOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public StatsAffiliaterailComLinksApi? Stats { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Link? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && PartnerId.ValueEquals(other.PartnerId)
            && Param.ValueEquals(other.Param)
            && Value.ValueEquals(other.Value)
            && DestinationUrl.ValueEquals(other.DestinationUrl)
            && Url.ValueEquals(other.Url)
            && ShortUrl.ValueEquals(other.ShortUrl)
            && ShortSlug.ValueEquals(other.ShortSlug)
            && ShortDomain.ValueEquals(other.ShortDomain)
            && Label.ValueEquals(other.Label)
            && RateOverride.ValueEquals(other.RateOverride)
            && Stats.ValueEquals(other.Stats)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(PartnerId);
        hash.AddValue(Param);
        hash.AddValue(Value);
        hash.AddValue(DestinationUrl);
        hash.AddValue(Url);
        hash.AddValue(ShortUrl);
        hash.AddValue(ShortSlug);
        hash.AddValue(ShortDomain);
        hash.AddValue(Label);
        hash.AddValue(RateOverride);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
