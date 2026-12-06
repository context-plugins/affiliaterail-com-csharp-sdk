using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record MoneyDelta
{
    /// <summary>
    /// current minus previous, integer minor units in the report's currency
    /// </summary>
    [JsonPropertyName("absolute_minor")]
    public required int AbsoluteMinor { get; init; }

    /// <summary>
    /// The change as basis points of the previous value: +2083 = +20.83%. Null when the previous period was zero.
    /// </summary>
    [JsonPropertyName("change_bps")]
    public required int? ChangeBps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
