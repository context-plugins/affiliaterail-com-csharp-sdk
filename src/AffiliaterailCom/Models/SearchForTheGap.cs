using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// Set when under 10 match and the question had a topic: pass it to <c>POST /searches</c> to look for more. Asking never starts a search
/// </summary>
public record SearchForTheGap
{
    [JsonInclude]
    [JsonPropertyName("type")]
    public string Type { get; private init; } = "topic";

    [JsonPropertyName("seed")]
    public required string Seed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
