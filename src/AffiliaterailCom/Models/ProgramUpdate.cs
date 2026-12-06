using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record ProgramUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [MinLength(1)]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_name")]
    [MinLength(1)]
    public string? ProductName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website_url")]
    [Format(FormatKind.Uri)]
    public string? WebsiteUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSequence? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terms_url")]
    [Format(FormatKind.Uri)]
    public string? TermsUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cookie_days")]
    [Minimum(1)]
    [Maximum(365)]
    public int? CookieDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commission_on_net_revenue")]
    public bool? CommissionOnNetRevenue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holding_period_days")]
    [Minimum(0)]
    [Maximum(180)]
    public int? HoldingPeriodDays { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min_payout_minor")]
    [Minimum(0)]
    public int? MinPayoutMinor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payout_term")]
    public PayoutTerm? PayoutTerm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("block_self_referrals")]
    public bool? BlockSelfReferrals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blocked_countries")]
    public IReadOnlyList<string>? BlockedCountries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("require_tax_forms")]
    public bool? RequireTaxForms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProgramUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ProductName.ValueEquals(other.ProductName)
            && WebsiteUrl.ValueEquals(other.WebsiteUrl)
            && Status.ValueEquals(other.Status)
            && TermsUrl.ValueEquals(other.TermsUrl)
            && CookieDays.ValueEquals(other.CookieDays)
            && CommissionOnNetRevenue.ValueEquals(other.CommissionOnNetRevenue)
            && HoldingPeriodDays.ValueEquals(other.HoldingPeriodDays)
            && MinPayoutMinor.ValueEquals(other.MinPayoutMinor)
            && PayoutTerm.ValueEquals(other.PayoutTerm)
            && BlockSelfReferrals.ValueEquals(other.BlockSelfReferrals)
            && BlockedCountries.ValueEquals(other.BlockedCountries)
            && RequireTaxForms.ValueEquals(other.RequireTaxForms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ProductName);
        hash.AddValue(WebsiteUrl);
        hash.AddValue(Status);
        hash.AddValue(TermsUrl);
        hash.AddValue(CookieDays);
        hash.AddValue(CommissionOnNetRevenue);
        hash.AddValue(HoldingPeriodDays);
        hash.AddValue(MinPayoutMinor);
        hash.AddValue(PayoutTerm);
        hash.AddValue(BlockSelfReferrals);
        hash.AddValue(BlockedCountries);
        hash.AddValue(RequireTaxForms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
