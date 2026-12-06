using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderDealCreate
{
    /// <summary>
    /// A saved prospect. The deal starts from the brand's default offer.
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terms")]
    public FinderDealTerms? Terms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
