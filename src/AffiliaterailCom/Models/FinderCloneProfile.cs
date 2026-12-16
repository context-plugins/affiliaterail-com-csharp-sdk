using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCloneProfile
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_clone_profile";

    /// <summary>
    /// The creators read, at most ten
    /// </summary>
    [JsonPropertyName("seeds")]
    public required IReadOnlyList<FinderCloneSeed> Seeds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lines that aren't a creator we can read, and why
    /// </summary>
    [JsonPropertyName("rejected")]
    public required IReadOnlyList<Rejected> Rejected
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Advice on the number of creators: three to seven works best
    /// </summary>
    [JsonPropertyName("warning")]
    public required string? Warning { get; init; }

    /// <summary>
    /// Labels of creators we couldn't read. The profile is written from the rest.
    /// </summary>
    [JsonPropertyName("unread")]
    public required IReadOnlyList<string> Unread
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// False when the profile has no topic, brand or hashtag, so a search would find nothing. Edit it before you start one.
    /// </summary>
    [JsonPropertyName("searchable")]
    public required bool Searchable { get; init; }

    [JsonPropertyName("profile")]
    public required FinderCloneProfileBody Profile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderCloneProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Seeds.ValueEquals(other.Seeds)
            && Rejected.ValueEquals(other.Rejected)
            && Warning.ValueEquals(other.Warning)
            && Unread.ValueEquals(other.Unread)
            && Searchable.ValueEquals(other.Searchable)
            && Profile.ValueEquals(other.Profile)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Seeds);
        hash.AddValue(Rejected);
        hash.AddValue(Warning);
        hash.AddValue(Unread);
        hash.AddValue(Searchable);
        hash.AddValue(Profile);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
