using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderHideResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_hide_result";

    [JsonPropertyName("hidden")]
    public required IReadOnlyList<string> Hidden
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What the reason changed in the brand's settings, if anything
    /// </summary>
    [JsonPropertyName("effects")]
    public required IReadOnlyList<JsonElement> Effects
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderHideResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Hidden.ValueEquals(other.Hidden)
            && Effects.ValueEquals(other.Effects)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Hidden);
        hash.AddValue(Effects);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
