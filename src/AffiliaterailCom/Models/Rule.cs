using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Rule
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?flw_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "rule";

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

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    [JsonPropertyName("trigger")]
    public required Trigger Trigger
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("rate_type")]
    public required RateType RateType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Basis points for percent, minor units for fixed. The fallback when no branch matches.
    /// </summary>
    [JsonPropertyName("rate_value")]
    public required int RateValue { get; init; }

    [JsonPropertyName("approval_mode")]
    public required ApprovalMode ApprovalMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("approval_delay_days")]
    public required int? ApprovalDelayDays { get; init; }

    /// <summary>
    /// Lower runs first
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComCommissionRulesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [JsonPropertyName("switch_to_group_id")]
    [RegularExpression("^(sample_)?grp_")]
    public required string? SwitchToGroupId { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("branches")]
    public required IReadOnlyList<RuleBranch> Branches
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(Rule? other)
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
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Trigger.ValueEquals(other.Trigger)
            && Action.ValueEquals(other.Action)
            && RateType.ValueEquals(other.RateType)
            && RateValue.ValueEquals(other.RateValue)
            && ApprovalMode.ValueEquals(other.ApprovalMode)
            && ApprovalDelayDays.ValueEquals(other.ApprovalDelayDays)
            && Priority.ValueEquals(other.Priority)
            && Status.ValueEquals(other.Status)
            && SwitchToGroupId.ValueEquals(other.SwitchToGroupId)
            && Metadata.ValueEquals(other.Metadata)
            && Branches.ValueEquals(other.Branches)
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
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Trigger);
        hash.AddValue(Action);
        hash.AddValue(RateType);
        hash.AddValue(RateValue);
        hash.AddValue(ApprovalMode);
        hash.AddValue(ApprovalDelayDays);
        hash.AddValue(Priority);
        hash.AddValue(Status);
        hash.AddValue(SwitchToGroupId);
        hash.AddValue(Metadata);
        hash.AddValue(Branches);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
