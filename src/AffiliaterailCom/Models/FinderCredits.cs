using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderCredits
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_credits";

    [JsonPropertyName("balances")]
    public required IReadOnlyList<FinderCreditBalance> Balances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderCredits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Balances.ValueEquals(other.Balances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Balances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
