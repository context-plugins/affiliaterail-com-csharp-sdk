using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Resource
{
    /// <summary>
    /// Prefixed id (<c>res_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?res_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "resource";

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

    [JsonPropertyName("kind")]
    public required KindAffiliaterailComResourcesApi Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("folder")]
    public required string? Folder { get; init; }

    [JsonPropertyName("mime_type")]
    public required string? MimeType { get; init; }

    [JsonPropertyName("size_bytes")]
    public required int? SizeBytes { get; init; }

    /// <summary>
    /// Empty means every group sees it
    /// </summary>
    [JsonPropertyName("group_ids")]
    public required IReadOnlyList<string> GroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tag_ids")]
    public required IReadOnlyList<string> TagIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("position")]
    public required int Position { get; init; }

    [JsonPropertyName("published")]
    public required bool Published { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("published_at")]
    public required DateTimeOffset? PublishedAt { get; init; }

    /// <summary>
    /// Your own key/value data, stored as given
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Resource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProgramId.ValueEquals(other.ProgramId)
            && Kind.ValueEquals(other.Kind)
            && Title.ValueEquals(other.Title)
            && Url.ValueEquals(other.Url)
            && Folder.ValueEquals(other.Folder)
            && MimeType.ValueEquals(other.MimeType)
            && SizeBytes.ValueEquals(other.SizeBytes)
            && GroupIds.ValueEquals(other.GroupIds)
            && TagIds.ValueEquals(other.TagIds)
            && Position.ValueEquals(other.Position)
            && Published.ValueEquals(other.Published)
            && PublishedAt.ValueEquals(other.PublishedAt)
            && Metadata.ValueEquals(other.Metadata)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(ProgramId);
        hash.AddValue(Kind);
        hash.AddValue(Title);
        hash.AddValue(Url);
        hash.AddValue(Folder);
        hash.AddValue(MimeType);
        hash.AddValue(SizeBytes);
        hash.AddValue(GroupIds);
        hash.AddValue(TagIds);
        hash.AddValue(Position);
        hash.AddValue(Published);
        hash.AddValue(PublishedAt);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
