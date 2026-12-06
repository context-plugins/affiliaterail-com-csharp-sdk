using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Author
{
    /// <summary>
    /// The author's team member id (<c>GET /team</c>), or null when they've left the team
    /// </summary>
    [JsonPropertyName("member_id")]
    public required string? MemberId { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
