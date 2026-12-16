using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSaveResult
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_save_result";

    /// <summary>
    /// The ids that weren't saved before this call
    /// </summary>
    [JsonPropertyName("saved")]
    public required IReadOnlyList<string> Saved
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when the brand has no default offer yet, so these have no deal until one is written
    /// </summary>
    [JsonPropertyName("needs_offer")]
    public required bool NeedsOffer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderSaveResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Saved.ValueEquals(other.Saved)
            && NeedsOffer.ValueEquals(other.NeedsOffer)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Saved);
        hash.AddValue(NeedsOffer);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
