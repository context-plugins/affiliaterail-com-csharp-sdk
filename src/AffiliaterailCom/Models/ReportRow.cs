using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record ReportRow
{
    /// <summary>
    /// The grouping value: an id, a product name, an ISO day, or <c>direct</c>. Null is "none".
    /// </summary>
    [JsonPropertyName("key")]
    public required string? Key { get; init; }

    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("clicks")]
    public required int? Clicks { get; init; }

    [JsonPropertyName("leads")]
    public required int? Leads { get; init; }

    [JsonPropertyName("customers")]
    public required int Customers { get; init; }

    [JsonPropertyName("sales")]
    public required int Sales { get; init; }

    [JsonPropertyName("refunded")]
    public required int Refunded { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("revenue_minor")]
    public required int RevenueMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("commissions_minor")]
    public required int CommissionsMinor { get; init; }

    /// <summary>
    /// customers / clicks in basis points; null with no clicks
    /// </summary>
    [JsonPropertyName("conversion_bps")]
    public required int? ConversionBps { get; init; }

    [JsonPropertyName("refund_bps")]
    public required int? RefundBps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
