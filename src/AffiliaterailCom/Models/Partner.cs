using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation;
using AffiliaterailCom.Core.Validation.Attributes;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Partner
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?part_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "partner";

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

    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("first_name")]
    public required string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public required string? LastName { get; init; }

    [JsonPropertyName("display_name")]
    public required string? DisplayName { get; init; }

    [JsonPropertyName("company_name")]
    public required string? CompanyName { get; init; }

    [JsonPropertyName("website_url")]
    public required string? WebsiteUrl { get; init; }

    [JsonPropertyName("country_code")]
    public required string? CountryCode { get; init; }

    [JsonPropertyName("language_code")]
    public required string? LanguageCode { get; init; }

    /// <summary>
    /// The <c>?ref=</c> value
    /// </summary>
    [JsonPropertyName("handle")]
    public required string Handle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusPending Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("decline_reason")]
    public required string? DeclineReason { get; init; }

    [JsonPropertyName("suspension_reason")]
    public required string? SuspensionReason { get; init; }

    /// <summary>
    /// The program's currency; every amount on this partner is in it
    /// </summary>
    [JsonPropertyName("currency")]
    [StringLength(3, MinimumLength = 3)]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-partner threshold override; null means the program's
    /// </summary>
    [JsonPropertyName("min_payout_minor")]
    public required int? MinPayoutMinor { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("terms_accepted_at")]
    public required DateTimeOffset? TermsAcceptedAt { get; init; }

    [JsonPropertyName("terms_version")]
    public required string? TermsVersion { get; init; }

    [JsonPropertyName("completed_onboarding")]
    public required bool CompletedOnboarding { get; init; }

    [JsonPropertyName("email_first_referral")]
    public required bool EmailFirstReferral { get; init; }

    [JsonPropertyName("email_new_referral")]
    public required bool EmailNewReferral { get; init; }

    [JsonPropertyName("email_payout_paid")]
    public required bool EmailPayoutPaid { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public PartnerStats? Stats { get; init; }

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

    public virtual bool Equals(Partner? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && GroupId.ValueEquals(other.GroupId)
            && Email.ValueEquals(other.Email)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && DisplayName.ValueEquals(other.DisplayName)
            && CompanyName.ValueEquals(other.CompanyName)
            && WebsiteUrl.ValueEquals(other.WebsiteUrl)
            && CountryCode.ValueEquals(other.CountryCode)
            && LanguageCode.ValueEquals(other.LanguageCode)
            && Handle.ValueEquals(other.Handle)
            && Status.ValueEquals(other.Status)
            && DeclineReason.ValueEquals(other.DeclineReason)
            && SuspensionReason.ValueEquals(other.SuspensionReason)
            && Currency.ValueEquals(other.Currency)
            && MinPayoutMinor.ValueEquals(other.MinPayoutMinor)
            && TermsAcceptedAt.ValueEquals(other.TermsAcceptedAt)
            && TermsVersion.ValueEquals(other.TermsVersion)
            && CompletedOnboarding.ValueEquals(other.CompletedOnboarding)
            && EmailFirstReferral.ValueEquals(other.EmailFirstReferral)
            && EmailNewReferral.ValueEquals(other.EmailNewReferral)
            && EmailPayoutPaid.ValueEquals(other.EmailPayoutPaid)
            && Metadata.ValueEquals(other.Metadata)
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
        hash.AddValue(ProgramId);
        hash.AddValue(GroupId);
        hash.AddValue(Email);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(DisplayName);
        hash.AddValue(CompanyName);
        hash.AddValue(WebsiteUrl);
        hash.AddValue(CountryCode);
        hash.AddValue(LanguageCode);
        hash.AddValue(Handle);
        hash.AddValue(Status);
        hash.AddValue(DeclineReason);
        hash.AddValue(SuspensionReason);
        hash.AddValue(Currency);
        hash.AddValue(MinPayoutMinor);
        hash.AddValue(TermsAcceptedAt);
        hash.AddValue(TermsVersion);
        hash.AddValue(CompletedOnboarding);
        hash.AddValue(EmailFirstReferral);
        hash.AddValue(EmailNewReferral);
        hash.AddValue(EmailPayoutPaid);
        hash.AddValue(Metadata);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
