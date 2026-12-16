using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record RiskFlag
{
    /// <summary>
    /// Prefixed id (<c>rsk_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?rsk_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "risk_flag";

    [JsonPropertyName("kind")]
    public required string Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("severity")]
    public required Severity Severity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusOpen Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What the check saw: rates, ids, windows
    /// </summary>
    [JsonPropertyName("evidence")]
    public required IReadOnlyDictionary<string, JsonElement> Evidence
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonPropertyName("partner")]
    public required PartnerAffiliaterailComRiskApi? Partner { get; init; }

    [JsonPropertyName("customer")]
    public required CustomerAffiliaterailComRiskApi? Customer { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    [JsonPropertyName("resolved_by")]
    public required string? ResolvedBy { get; init; }

    [JsonPropertyName("resolution_note")]
    public required string? ResolutionNote { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RiskFlag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && Kind.ValueEquals(other.Kind)
            && Severity.ValueEquals(other.Severity)
            && Status.ValueEquals(other.Status)
            && Evidence.ValueEquals(other.Evidence)
            && Partner.ValueEquals(other.Partner)
            && Customer.ValueEquals(other.Customer)
            && ResolvedAt.ValueEquals(other.ResolvedAt)
            && ResolvedBy.ValueEquals(other.ResolvedBy)
            && ResolutionNote.ValueEquals(other.ResolutionNote)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(Kind);
        hash.AddValue(Severity);
        hash.AddValue(Status);
        hash.AddValue(Evidence);
        hash.AddValue(Partner);
        hash.AddValue(Customer);
        hash.AddValue(ResolvedAt);
        hash.AddValue(ResolvedBy);
        hash.AddValue(ResolutionNote);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
