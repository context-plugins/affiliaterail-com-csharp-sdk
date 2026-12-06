using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record RuleCreate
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

    [JsonPropertyName("name")]
    [MinLength(1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public string? GroupId { get; init; }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public string? PartnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public Trigger? Trigger { get; init; } = Trigger.NewPayment;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public ActionEnum? Action { get; init; } = ActionEnum.GenerateCommission;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_type")]
    public RateType? RateType { get; init; } = RateType.Percent;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_value")]
    [Minimum(0)]
    public int? RateValue { get; init; } = 2000;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_mode")]
    public ApprovalMode? ApprovalMode { get; init; } = ApprovalMode.Immediate;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_delay_days")]
    [Minimum(1)]
    public int? ApprovalDelayDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; } = 100;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAffiliaterailComCommissionRulesApi? Status { get; init; } = StatusAffiliaterailComCommissionRulesApi.Active;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branches")]
    public IReadOnlyList<BranchWithoutPosition>? Branches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProgramId.ValueEquals(other.ProgramId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && GroupId.ValueEquals(other.GroupId)
            && PartnerId.ValueEquals(other.PartnerId)
            && Trigger.ValueEquals(other.Trigger)
            && Action.ValueEquals(other.Action)
            && RateType.ValueEquals(other.RateType)
            && RateValue.ValueEquals(other.RateValue)
            && ApprovalMode.ValueEquals(other.ApprovalMode)
            && ApprovalDelayDays.ValueEquals(other.ApprovalDelayDays)
            && Priority.ValueEquals(other.Priority)
            && Status.ValueEquals(other.Status)
            && Branches.ValueEquals(other.Branches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProgramId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(GroupId);
        hash.AddValue(PartnerId);
        hash.AddValue(Trigger);
        hash.AddValue(Action);
        hash.AddValue(RateType);
        hash.AddValue(RateValue);
        hash.AddValue(ApprovalMode);
        hash.AddValue(ApprovalDelayDays);
        hash.AddValue(Priority);
        hash.AddValue(Status);
        hash.AddValue(Branches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
