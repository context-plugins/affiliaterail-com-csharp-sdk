using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Actor
{
    [JsonPropertyName("kind")]
    public required KindActor Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The teammate's id from <c>GET /team</c>, or null for the system
    /// </summary>
    [JsonPropertyName("member_id")]
    public required string? MemberId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
