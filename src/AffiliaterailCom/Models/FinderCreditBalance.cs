using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderCreditBalance
{
    [JsonPropertyName("kind")]
    public required KindSearch Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This period's allowance. Null means no limit.
    /// </summary>
    [JsonPropertyName("allowance")]
    public required int? Allowance { get; init; }

    /// <summary>
    /// Spent this period, net of refunds
    /// </summary>
    [JsonPropertyName("spent")]
    public required int Spent { get; init; }

    /// <summary>
    /// Left, bonus credits included. Null means no limit.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required int? Remaining { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("resets_at")]
    public required DateTimeOffset ResetsAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
