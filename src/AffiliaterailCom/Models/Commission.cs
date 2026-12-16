using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Commission
{
    /// <summary>
    /// Prefixed id (<c>com_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?com_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "commission";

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
    public required string PartnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [JsonPropertyName("sale_id")]
    [RegularExpression("^(sample_)?sale_")]
    public required string? SaleId { get; init; }

    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [JsonPropertyName("customer_id")]
    [RegularExpression("^(sample_)?cus_")]
    public required string? CustomerId { get; init; }

    /// <summary>
    /// Which commission rule produced it
    /// </summary>
    [JsonPropertyName("rule_id")]
    [RegularExpression("^(sample_)?flw_")]
    public required string? RuleId { get; init; }

    /// <summary>
    /// And which branch
    /// </summary>
    [JsonPropertyName("rule_branch_id")]
    [RegularExpression("^(sample_)?flb_")]
    public required string? RuleBranchId { get; init; }

    [JsonPropertyName("kind")]
    public required Kind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("revenue_minor")]
    public required int? RevenueMinor { get; init; }

    /// <summary>
    /// ISO-4217
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComCommissionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("mature_at")]
    public required DateTimeOffset? MatureAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("approved_at")]
    public required DateTimeOffset? ApprovedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("voided_at")]
    public required DateTimeOffset? VoidedAt { get; init; }

    [JsonPropertyName("void_reason")]
    public required string? VoidReason { get; init; }

    /// <summary>
    /// Prefixed id (<c>pyt_…</c>)
    /// </summary>
    [JsonPropertyName("payout_id")]
    [RegularExpression("^(sample_)?pyt_")]
    public required string? PayoutId { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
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

    public virtual bool Equals(Commission? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && PartnerId.ValueEquals(other.PartnerId)
            && SaleId.ValueEquals(other.SaleId)
            && CustomerId.ValueEquals(other.CustomerId)
            && RuleId.ValueEquals(other.RuleId)
            && RuleBranchId.ValueEquals(other.RuleBranchId)
            && Kind.ValueEquals(other.Kind)
            && AmountMinor.ValueEquals(other.AmountMinor)
            && RevenueMinor.ValueEquals(other.RevenueMinor)
            && Currency.ValueEquals(other.Currency)
            && Status.ValueEquals(other.Status)
            && MatureAt.ValueEquals(other.MatureAt)
            && ApprovedAt.ValueEquals(other.ApprovedAt)
            && VoidedAt.ValueEquals(other.VoidedAt)
            && VoidReason.ValueEquals(other.VoidReason)
            && PayoutId.ValueEquals(other.PayoutId)
            && Metadata.ValueEquals(other.Metadata)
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
        hash.AddValue(SaleId);
        hash.AddValue(CustomerId);
        hash.AddValue(RuleId);
        hash.AddValue(RuleBranchId);
        hash.AddValue(Kind);
        hash.AddValue(AmountMinor);
        hash.AddValue(RevenueMinor);
        hash.AddValue(Currency);
        hash.AddValue(Status);
        hash.AddValue(MatureAt);
        hash.AddValue(ApprovedAt);
        hash.AddValue(VoidedAt);
        hash.AddValue(VoidReason);
        hash.AddValue(PayoutId);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
