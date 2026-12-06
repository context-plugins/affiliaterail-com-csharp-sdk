using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderTargeting
{
    [JsonPropertyName("size_preference")]
    public required SizePreference SizePreference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 3166-1 alpha-2, upper case
    /// </summary>
    [JsonPropertyName("target_countries")]
    public required IReadOnlyList<string> TargetCountries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>boost</c> ranks target countries higher; <c>hide</c> leaves known other countries out of Discover
    /// </summary>
    [JsonPropertyName("strictness")]
    public required Strictness Strictness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 639-1
    /// </summary>
    [JsonPropertyName("languages")]
    public required IReadOnlyList<string> Languages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderTargeting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SizePreference.ValueEquals(other.SizePreference)
            && TargetCountries.ValueEquals(other.TargetCountries)
            && Strictness.ValueEquals(other.Strictness)
            && Languages.ValueEquals(other.Languages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SizePreference);
        hash.AddValue(TargetCountries);
        hash.AddValue(Strictness);
        hash.AddValue(Languages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
