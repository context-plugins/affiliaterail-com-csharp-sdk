using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record ErrorWithTypeAffiliaterailComTaxFormsApi
{
    [JsonPropertyName("type")]
    public required TypeError Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("param")]
    public string? Param { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
