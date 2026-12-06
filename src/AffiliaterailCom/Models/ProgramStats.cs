using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record ProgramStats
{
    [JsonPropertyName("partners")]
    public required int Partners { get; init; }

    [JsonPropertyName("active_partners")]
    public required int ActivePartners { get; init; }

    [JsonPropertyName("clicks")]
    public required int Clicks { get; init; }

    [JsonPropertyName("referrals")]
    public required int Referrals { get; init; }

    [JsonPropertyName("customers")]
    public required int Customers { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("sales_minor")]
    public required int SalesMinor { get; init; }

    /// <summary>
    /// Integer minor units (cents, pence). Never a float, never a string.
    /// </summary>
    [JsonPropertyName("commissions_minor")]
    public required int CommissionsMinor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
