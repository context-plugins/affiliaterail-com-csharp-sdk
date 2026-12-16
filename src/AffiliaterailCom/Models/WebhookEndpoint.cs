using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record WebhookEndpoint
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?whe_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "webhook_endpoint";

    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string? PartnerId { get; init; }

    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_types")]
    public required IReadOnlyList<string> EventTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Shown once, on creation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secret")]
    public string? Secret { get; init; }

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

    public virtual bool Equals(WebhookEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && PartnerId.ValueEquals(other.PartnerId)
            && Url.ValueEquals(other.Url)
            && EventTypes.ValueEquals(other.EventTypes)
            && Enabled.ValueEquals(other.Enabled)
            && Secret.ValueEquals(other.Secret)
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
        hash.AddValue(ProgramId);
        hash.AddValue(PartnerId);
        hash.AddValue(Url);
        hash.AddValue(EventTypes);
        hash.AddValue(Enabled);
        hash.AddValue(Secret);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
