using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderListMembersResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_list_members_result";

    /// <summary>
    /// Prefixed id (<c>fls_…</c>)
    /// </summary>
    [JsonPropertyName("list_id")]
    [RegularExpression("^(sample_)?fls_")]
    public required string ListId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("changed")]
    public required int Changed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
