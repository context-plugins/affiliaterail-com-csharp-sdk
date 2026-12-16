using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderAsk
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_ask";

    /// <summary>
    /// The filters the question set. Only what the question said or plainly meant
    /// </summary>
    [JsonPropertyName("understood")]
    public required Understood Understood
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Parts of the question no filter can hold, in your words
    /// </summary>
    [JsonPropertyName("not_understood")]
    public required IReadOnlyList<string> NotUnderstood
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How many of this brand's prospects match
    /// </summary>
    [JsonPropertyName("matched")]
    public required int Matched { get; init; }

    /// <summary>
    /// The first matches, best fit first
    /// </summary>
    [JsonPropertyName("prospects")]
    public required IReadOnlyList<FinderProspect> Prospects
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set when under 10 match and the question had a topic: pass it to <c>POST /searches</c> to look for more. Asking never starts a search
    /// </summary>
    [JsonPropertyName("search_for_the_gap")]
    public required SearchForTheGap? SearchForTheGap { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderAsk? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Understood.ValueEquals(other.Understood)
            && NotUnderstood.ValueEquals(other.NotUnderstood)
            && Matched.ValueEquals(other.Matched)
            && Prospects.ValueEquals(other.Prospects)
            && SearchForTheGap.ValueEquals(other.SearchForTheGap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Understood);
        hash.AddValue(NotUnderstood);
        hash.AddValue(Matched);
        hash.AddValue(Prospects);
        hash.AddValue(SearchForTheGap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
