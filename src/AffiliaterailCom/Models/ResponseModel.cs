using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// What came back. Nulls before the first try.
/// </summary>
public record ResponseModel
{
    [JsonPropertyName("status")]
    public required int? Status { get; init; }

    [JsonPropertyName("body")]
    public required string? Body { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
