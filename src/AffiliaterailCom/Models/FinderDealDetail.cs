using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderDealDetail
{
    /// <summary>
    /// Prefixed id (<c>fdl_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fdl_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_deal";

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

    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("prospect_name")]
    public required string ProspectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>saved</c> terms can change. <c>agreed</c> and <c>activated</c> are frozen.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAffiliaterailComRecruitAffiliatesAiApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Goes up by one each time new terms are offered
    /// </summary>
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    [JsonPropertyName("terms")]
    public required FinderDealTerms? Terms { get; init; }

    [JsonPropertyName("terms_summary")]
    public required string? TermsSummary { get; init; }

    [JsonPropertyName("verdict")]
    public required Verdict? Verdict { get; init; }

    [JsonPropertyName("their_ask")]
    public required string? TheirAsk { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("agreed_at")]
    public required DateTimeOffset? AgreedAt { get; init; }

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

    /// <summary>
    /// Every version of the terms, oldest first
    /// </summary>
    [JsonPropertyName("versions")]
    public required IReadOnlyList<FinderDealVersion> Versions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderDealDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && BrandId.ValueEquals(other.BrandId)
            && ProspectId.ValueEquals(other.ProspectId)
            && ProspectName.ValueEquals(other.ProspectName)
            && Status.ValueEquals(other.Status)
            && Version.ValueEquals(other.Version)
            && Terms.ValueEquals(other.Terms)
            && TermsSummary.ValueEquals(other.TermsSummary)
            && Verdict.ValueEquals(other.Verdict)
            && TheirAsk.ValueEquals(other.TheirAsk)
            && Notes.ValueEquals(other.Notes)
            && AgreedAt.ValueEquals(other.AgreedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Versions.ValueEquals(other.Versions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(BrandId);
        hash.AddValue(ProspectId);
        hash.AddValue(ProspectName);
        hash.AddValue(Status);
        hash.AddValue(Version);
        hash.AddValue(Terms);
        hash.AddValue(TermsSummary);
        hash.AddValue(Verdict);
        hash.AddValue(TheirAsk);
        hash.AddValue(Notes);
        hash.AddValue(AgreedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Versions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
