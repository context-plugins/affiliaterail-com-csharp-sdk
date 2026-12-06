using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// Totals against the previous period, basis points and all integers. Null when <c>compare=none</c>.
/// </summary>
public record ReportDelta
{
    [JsonPropertyName("clicks")]
    public required CountDelta? Clicks { get; init; }

    [JsonPropertyName("leads")]
    public required CountDelta? Leads { get; init; }

    [JsonPropertyName("customers")]
    public required CountDelta? Customers { get; init; }

    [JsonPropertyName("sales")]
    public required CountDelta? Sales { get; init; }

    [JsonPropertyName("refunded")]
    public required CountDelta? Refunded { get; init; }

    [JsonPropertyName("revenue")]
    public required MoneyDelta Revenue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("commissions")]
    public required MoneyDelta Commissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
