using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Customer
{
    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?cus_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "customer";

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
    /// Prefixed id (<c>ref_…</c>)
    /// </summary>
    [JsonPropertyName("referral_id")]
    [RegularExpression("^(sample_)?ref_")]
    public required string? ReferralId { get; init; }

    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("link_id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string? LinkId { get; init; }

    /// <summary>
    /// Prefixed id (<c>cpn_…</c>)
    /// </summary>
    [JsonPropertyName("coupon_id")]
    [RegularExpression("^(sample_)?cpn_")]
    public required string? CouponId { get; init; }

    [JsonPropertyName("processor")]
    public required Processor? Processor { get; init; }

    [JsonPropertyName("external_customer_id")]
    public required string? ExternalCustomerId { get; init; }

    [JsonPropertyName("external_subscription_id")]
    public required string? ExternalSubscriptionId { get; init; }

    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("identifier")]
    public required string? Identifier { get; init; }

    [JsonPropertyName("status")]
    public required StatusRefunded Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tracked_by")]
    public required TrackedBy TrackedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("lead_at")]
    public required DateTimeOffset? LeadAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("converted_at")]
    public required DateTimeOffset? ConvertedAt { get; init; }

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

    public virtual bool Equals(Customer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && PartnerId.ValueEquals(other.PartnerId)
            && ReferralId.ValueEquals(other.ReferralId)
            && LinkId.ValueEquals(other.LinkId)
            && CouponId.ValueEquals(other.CouponId)
            && Processor.ValueEquals(other.Processor)
            && ExternalCustomerId.ValueEquals(other.ExternalCustomerId)
            && ExternalSubscriptionId.ValueEquals(other.ExternalSubscriptionId)
            && Email.ValueEquals(other.Email)
            && Name.ValueEquals(other.Name)
            && Identifier.ValueEquals(other.Identifier)
            && Status.ValueEquals(other.Status)
            && TrackedBy.ValueEquals(other.TrackedBy)
            && LeadAt.ValueEquals(other.LeadAt)
            && ConvertedAt.ValueEquals(other.ConvertedAt)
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
        hash.AddValue(ReferralId);
        hash.AddValue(LinkId);
        hash.AddValue(CouponId);
        hash.AddValue(Processor);
        hash.AddValue(ExternalCustomerId);
        hash.AddValue(ExternalSubscriptionId);
        hash.AddValue(Email);
        hash.AddValue(Name);
        hash.AddValue(Identifier);
        hash.AddValue(Status);
        hash.AddValue(TrackedBy);
        hash.AddValue(LeadAt);
        hash.AddValue(ConvertedAt);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
