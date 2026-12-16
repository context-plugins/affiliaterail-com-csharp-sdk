using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Application
{
    /// <summary>
    /// Prefixed id (<c>app_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?app_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "application";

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
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonPropertyName("group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public required string? GroupId { get; init; }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string? PartnerId { get; init; }

    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answers")]
    public JsonElement? Answers { get; init; }

    [JsonPropertyName("source")]
    public required string? Source { get; init; }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reviewed_by_user_id")]
    public required string? ReviewedByUserId { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("reviewed_at")]
    public required DateTimeOffset? ReviewedAt { get; init; }

    [JsonPropertyName("rejection_reason")]
    public required string? RejectionReason { get; init; }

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

    public virtual bool Equals(Application? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && GroupId.ValueEquals(other.GroupId)
            && PartnerId.ValueEquals(other.PartnerId)
            && Email.ValueEquals(other.Email)
            && Answers.ValueEquals(other.Answers)
            && Source.ValueEquals(other.Source)
            && Status.ValueEquals(other.Status)
            && ReviewedByUserId.ValueEquals(other.ReviewedByUserId)
            && ReviewedAt.ValueEquals(other.ReviewedAt)
            && RejectionReason.ValueEquals(other.RejectionReason)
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
        hash.AddValue(GroupId);
        hash.AddValue(PartnerId);
        hash.AddValue(Email);
        hash.AddValue(Answers);
        hash.AddValue(Source);
        hash.AddValue(Status);
        hash.AddValue(ReviewedByUserId);
        hash.AddValue(ReviewedAt);
        hash.AddValue(RejectionReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
