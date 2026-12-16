using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSegment
{
    /// <summary>
    /// Prefixed id (<c>fseg_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fseg_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_segment";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId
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

    /// <summary>
    /// pink, sky, lilac, mint or coral
    /// </summary>
    [JsonPropertyName("colour")]
    public required string? Colour { get; init; }

    /// <summary>
    /// The saved filter, as the app stores it. Null when it no longer reads, and then the segment matches nobody.
    /// </summary>
    [JsonPropertyName("filter")]
    public required IReadOnlyDictionary<string, JsonElement>? Filter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Saved prospects in it now
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// How many of them have an email address
    /// </summary>
    [JsonPropertyName("with_email")]
    public required int WithEmail { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderSegment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && BrandId.ValueEquals(other.BrandId)
            && Name.ValueEquals(other.Name)
            && Colour.ValueEquals(other.Colour)
            && Filter.ValueEquals(other.Filter)
            && Count.ValueEquals(other.Count)
            && WithEmail.ValueEquals(other.WithEmail)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(BrandId);
        hash.AddValue(Name);
        hash.AddValue(Colour);
        hash.AddValue(Filter);
        hash.AddValue(Count);
        hash.AddValue(WithEmail);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
