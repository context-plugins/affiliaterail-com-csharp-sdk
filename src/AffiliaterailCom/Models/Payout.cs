using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Payout
{
    /// <summary>
    /// Prefixed id (<c>pyt_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?pyt_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "payout";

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
    /// Prefixed id (<c>batch_…</c>)
    /// </summary>
    [JsonPropertyName("batch_id")]
    [RegularExpression("^(sample_)?batch_")]
    public required string? BatchId { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("amount_minor")]
    public required int AmountMinor { get; init; }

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

    [JsonPropertyName("method")]
    public required Method? Method { get; init; }

    [JsonPropertyName("status")]
    public required StatusAffiliaterailComPayoutsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why this partner was not paid this period, in words
    /// </summary>
    [JsonPropertyName("not_eligible_reason")]
    public required string? NotEligibleReason { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("error_code")]
    public required string? ErrorCode { get; init; }

    [JsonPropertyName("error_message")]
    public required string? ErrorMessage { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("period_start")]
    public required DateTimeOffset? PeriodStart { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("period_end")]
    public required DateTimeOffset? PeriodEnd { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("paid_at")]
    public required DateTimeOffset? PaidAt { get; init; }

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

    public virtual bool Equals(Payout? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && PartnerId.ValueEquals(other.PartnerId)
            && BatchId.ValueEquals(other.BatchId)
            && AmountMinor.ValueEquals(other.AmountMinor)
            && Currency.ValueEquals(other.Currency)
            && Method.ValueEquals(other.Method)
            && Status.ValueEquals(other.Status)
            && NotEligibleReason.ValueEquals(other.NotEligibleReason)
            && ExternalId.ValueEquals(other.ExternalId)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && PeriodStart.ValueEquals(other.PeriodStart)
            && PeriodEnd.ValueEquals(other.PeriodEnd)
            && PaidAt.ValueEquals(other.PaidAt)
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
        hash.AddValue(BatchId);
        hash.AddValue(AmountMinor);
        hash.AddValue(Currency);
        hash.AddValue(Method);
        hash.AddValue(Status);
        hash.AddValue(NotEligibleReason);
        hash.AddValue(ExternalId);
        hash.AddValue(ErrorCode);
        hash.AddValue(ErrorMessage);
        hash.AddValue(PeriodStart);
        hash.AddValue(PeriodEnd);
        hash.AddValue(PaidAt);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
