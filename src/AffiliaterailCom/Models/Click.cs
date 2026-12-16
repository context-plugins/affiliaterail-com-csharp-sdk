using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record Click
{
    /// <summary>
    /// Prefixed id (<c>clk_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?clk_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "click";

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

    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [JsonPropertyName("link_id")]
    [RegularExpression("^(sample_)?lnk_")]
    public required string? LinkId { get; init; }

    /// <summary>
    /// Prefixed id (<c>ref_…</c>)
    /// </summary>
    [JsonPropertyName("referral_id")]
    [RegularExpression("^(sample_)?ref_")]
    public required string? ReferralId { get; init; }

    [JsonPropertyName("user_agent")]
    public required string? UserAgent { get; init; }

    [JsonPropertyName("referer")]
    public required string? Referer { get; init; }

    [JsonPropertyName("country")]
    public required string? Country { get; init; }

    [JsonPropertyName("device")]
    public required string? Device { get; init; }

    [JsonPropertyName("landing_url")]
    public required string? LandingUrl { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
