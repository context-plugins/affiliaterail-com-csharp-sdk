using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record RuleRevision
{
    /// <summary>
    /// Prefixed id (<c>flr_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?flr_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "rule_revision";

    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [JsonPropertyName("rule_id")]
    [RegularExpression("^(sample_)?flw_")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The rule as it was BEFORE this edit
    /// </summary>
    [JsonPropertyName("snapshot")]
    public required RuleSnapshot Snapshot
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The signed-in merchant who saved the edit, or null when it came from the API, an import or a job
    /// </summary>
    [JsonPropertyName("changed_by")]
    [RegularExpression("^(sample_)?usr_")]
    public required string? ChangedBy { get; init; }

    /// <summary>
    /// When this version stopped being true, which is when the edit that replaced it was saved
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
