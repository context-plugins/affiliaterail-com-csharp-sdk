using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

/// <summary>
/// Marks this person do not contact across the organization. Lifting the mark is done in the app.
/// </summary>
public record DoNotContactFinderProspectUpdate
{
    [JsonPropertyName("reason")]
    public required ReasonDoNotContact Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
