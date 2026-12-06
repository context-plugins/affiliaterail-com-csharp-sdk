using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Validation;
using AffiliaterailCom.Core.Validation.Attributes;

namespace AffiliaterailCom.Models;

public record LinkCreate
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [JsonPropertyName("program_id")]
    [RegularExpression("^(sample_)?prg_")]
    public required string ProgramId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [JsonPropertyName("partner_id")]
    [RegularExpression("^(sample_)?part_")]
    public required string PartnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("destination_url")]
    [Format(FormatKind.Uri)]
    public required string DestinationUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tracking value; defaults to the partner's handle
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    [StringLength(64, MinimumLength = 2)]
    public string? Value { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("param")]
    [StringLength(32, MinimumLength = 1)]
    public string? Param { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
