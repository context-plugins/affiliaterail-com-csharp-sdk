using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record PayoutBatchCreate
{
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
    /// Last instant of the earning period
    /// </summary>
    [JsonPropertyName("period_end")]
    public required DateTimeOffset PeriodEnd { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_start")]
    public DateTimeOffset? PeriodStart { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partner_ids")]
    public IReadOnlyList<string>? PartnerIds { get; init; }

    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public string? GroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignore_threshold")]
    public bool? IgnoreThreshold { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PayoutBatchCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProgramId.ValueEquals(other.ProgramId)
            && PeriodEnd.ValueEquals(other.PeriodEnd)
            && PeriodStart.ValueEquals(other.PeriodStart)
            && PartnerIds.ValueEquals(other.PartnerIds)
            && GroupId.ValueEquals(other.GroupId)
            && IgnoreThreshold.ValueEquals(other.IgnoreThreshold)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProgramId);
        hash.AddValue(PeriodEnd);
        hash.AddValue(PeriodStart);
        hash.AddValue(PartnerIds);
        hash.AddValue(GroupId);
        hash.AddValue(IgnoreThreshold);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
