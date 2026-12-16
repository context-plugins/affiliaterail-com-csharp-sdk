using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderActivity
{
    /// <summary>
    /// <c>fact_...</c>
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_activity";

    /// <summary>
    /// What happened, like <c>stage.moved</c>, <c>note.added</c> or <c>reply.received</c>. The list is in the API guide.
    /// </summary>
    [JsonPropertyName("verb")]
    public required string Verb
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("actor")]
    public required Actor Actor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("prospect_id")]
    public required string? ProspectId { get; init; }

    [JsonPropertyName("prospect_name")]
    public required string? ProspectName { get; init; }

    [JsonPropertyName("campaign_id")]
    public required string? CampaignId { get; init; }

    [JsonPropertyName("deal_id")]
    public required string? DealId { get; init; }

    /// <summary>
    /// Small context: a stage pair, a reply kind, a count. Only the keys the API guide lists.
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyDictionary<string, JsonElement> Data
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderActivity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && Verb.ValueEquals(other.Verb)
            && Actor.ValueEquals(other.Actor)
            && ProspectId.ValueEquals(other.ProspectId)
            && ProspectName.ValueEquals(other.ProspectName)
            && CampaignId.ValueEquals(other.CampaignId)
            && DealId.ValueEquals(other.DealId)
            && Data.ValueEquals(other.Data)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(Verb);
        hash.AddValue(Actor);
        hash.AddValue(ProspectId);
        hash.AddValue(ProspectName);
        hash.AddValue(CampaignId);
        hash.AddValue(DealId);
        hash.AddValue(Data);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
