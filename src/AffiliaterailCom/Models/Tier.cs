using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Tier
{
    [JsonPropertyName("after_customers")]
    public required int AfterCustomers { get; init; }

    [JsonPropertyName("rate")]
    public required FinderDealRate Rate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
