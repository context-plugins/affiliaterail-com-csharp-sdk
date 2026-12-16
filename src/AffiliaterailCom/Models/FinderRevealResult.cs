using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderRevealResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_email_reveal";

    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when a usable address came back, or the prospect already had one
    /// </summary>
    [JsonPropertyName("found")]
    public required bool Found { get; init; }

    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    /// <summary>
    /// <c>unverified</c> covers catch-all domains too
    /// </summary>
    [JsonPropertyName("verification")]
    public required Verification? Verification { get; init; }

    /// <summary>
    /// Deprecated. Always null. We no longer report where an address was found.
    /// </summary>
    [JsonPropertyName("source")]
    public required string? Source { get; init; }

    /// <summary>
    /// True when this call spent one email credit
    /// </summary>
    [JsonPropertyName("charged")]
    public required bool Charged { get; init; }

    /// <summary>
    /// True when the credit was spent and then given back because nothing usable came back
    /// </summary>
    [JsonPropertyName("refunded")]
    public required bool Refunded { get; init; }

    [JsonPropertyName("already_revealed")]
    public required bool AlreadyRevealed { get; init; }

    /// <summary>
    /// Why nothing was found: <c>no_result</c>, <c>invalid</c>, <c>provider_failure</c>, <c>timeout</c> or <c>budget</c>
    /// </summary>
    [JsonPropertyName("reason_code")]
    public required string? ReasonCode { get; init; }

    /// <summary>
    /// The same, as a sentence you can show a person
    /// </summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    /// <summary>
    /// What we know about whether the address takes mail: <c>verified</c> (the mail server accepted it), <c>catch_all</c> (the server accepts every address, so it may still bounce), <c>mx_ok</c> (not checked itself, but its domain has a mail server), <c>unchecked</c> (nothing checked, or the check timed out) or <c>invalid</c>. Null when nothing was found.
    /// </summary>
    [JsonPropertyName("deliverability")]
    public required Deliverability? Deliverability { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
