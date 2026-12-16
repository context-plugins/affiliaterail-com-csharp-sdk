using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record RefundResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "refund";

    /// <summary>
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [JsonPropertyName("sale_id")]
    [RegularExpression("^(sample_)?sale_")]
    public required string SaleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("voided_commissions")]
    public required int VoidedCommissions { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("clawback_minor")]
    public required int ClawbackMinor { get; init; }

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

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("refunded_at")]
    public required DateTimeOffset RefundedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
