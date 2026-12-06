using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record CountDelta
{
    /// <summary>
    /// current minus previous
    /// </summary>
    [JsonPropertyName("absolute")]
    public required int Absolute { get; init; }

    /// <summary>
    /// The change as basis points of the previous value: +2083 = +20.83%. Null when the previous period was zero.
    /// </summary>
    [JsonPropertyName("change_bps")]
    public required int? ChangeBps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
