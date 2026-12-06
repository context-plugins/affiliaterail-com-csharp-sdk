using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record RiskFlagResolve
{
    /// <summary>
    /// <c>dismissed</c> closes it as a false alarm
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAffiliaterailComRiskApi? Status { get; init; } = StatusAffiliaterailComRiskApi.Resolved;

    /// <summary>
    /// What you found; required, and written to the audit log
    /// </summary>
    [JsonPropertyName("note")]
    [StringLength(1000, MinimumLength = 1)]
    public required string Note
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
