using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderExclusionResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_exclusion_result";

    [JsonPropertyName("added")]
    public required int Added { get; init; }

    [JsonPropertyName("unresolved")]
    public required int Unresolved { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
