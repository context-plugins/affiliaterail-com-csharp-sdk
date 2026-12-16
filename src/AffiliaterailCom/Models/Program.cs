using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Program
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "program";

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("product_name")]
    public required string ProductName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("website_url")]
    public required string WebsiteUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required StatusSequence Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("subdomain")]
    public required string Subdomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("custom_domain")]
    public required string? CustomDomain { get; init; }

    [JsonPropertyName("terms_url")]
    public required string? TermsUrl { get; init; }

    [JsonPropertyName("terms_version")]
    public required string? TermsVersion { get; init; }

    [JsonPropertyName("cookie_days")]
    public required int CookieDays { get; init; }

    [JsonPropertyName("url_params")]
    public required IReadOnlyList<string> UrlParams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("commission_on_net_revenue")]
    public required bool CommissionOnNetRevenue { get; init; }

    [JsonPropertyName("holding_period_days")]
    public required int HoldingPeriodDays { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("min_payout_minor")]
    public required int MinPayoutMinor { get; init; }

    [JsonPropertyName("payout_term")]
    public required PayoutTerm PayoutTerm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("payout_methods")]
    public required IReadOnlyList<PayoutMethod> PayoutMethods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("block_self_referrals")]
    public required bool BlockSelfReferrals { get; init; }

    [JsonPropertyName("blocked_countries")]
    public required IReadOnlyList<string> BlockedCountries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("require_tax_forms")]
    public required bool RequireTaxForms { get; init; }

    [JsonPropertyName("auto_payouts_enabled")]
    public required bool AutoPayoutsEnabled { get; init; }

    [JsonPropertyName("processor")]
    public required Processor? Processor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public ProgramStats? Stats { get; init; }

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

    public virtual bool Equals(Program? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && Name.ValueEquals(other.Name)
            && ProductName.ValueEquals(other.ProductName)
            && WebsiteUrl.ValueEquals(other.WebsiteUrl)
            && Currency.ValueEquals(other.Currency)
            && Status.ValueEquals(other.Status)
            && Subdomain.ValueEquals(other.Subdomain)
            && CustomDomain.ValueEquals(other.CustomDomain)
            && TermsUrl.ValueEquals(other.TermsUrl)
            && TermsVersion.ValueEquals(other.TermsVersion)
            && CookieDays.ValueEquals(other.CookieDays)
            && UrlParams.ValueEquals(other.UrlParams)
            && CommissionOnNetRevenue.ValueEquals(other.CommissionOnNetRevenue)
            && HoldingPeriodDays.ValueEquals(other.HoldingPeriodDays)
            && MinPayoutMinor.ValueEquals(other.MinPayoutMinor)
            && PayoutTerm.ValueEquals(other.PayoutTerm)
            && PayoutMethods.ValueEquals(other.PayoutMethods)
            && BlockSelfReferrals.ValueEquals(other.BlockSelfReferrals)
            && BlockedCountries.ValueEquals(other.BlockedCountries)
            && RequireTaxForms.ValueEquals(other.RequireTaxForms)
            && AutoPayoutsEnabled.ValueEquals(other.AutoPayoutsEnabled)
            && Processor.ValueEquals(other.Processor)
            && Stats.ValueEquals(other.Stats)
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
        hash.AddValue(Name);
        hash.AddValue(ProductName);
        hash.AddValue(WebsiteUrl);
        hash.AddValue(Currency);
        hash.AddValue(Status);
        hash.AddValue(Subdomain);
        hash.AddValue(CustomDomain);
        hash.AddValue(TermsUrl);
        hash.AddValue(TermsVersion);
        hash.AddValue(CookieDays);
        hash.AddValue(UrlParams);
        hash.AddValue(CommissionOnNetRevenue);
        hash.AddValue(HoldingPeriodDays);
        hash.AddValue(MinPayoutMinor);
        hash.AddValue(PayoutTerm);
        hash.AddValue(PayoutMethods);
        hash.AddValue(BlockSelfReferrals);
        hash.AddValue(BlockedCountries);
        hash.AddValue(RequireTaxForms);
        hash.AddValue(AutoPayoutsEnabled);
        hash.AddValue(Processor);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
