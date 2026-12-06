using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record Column
{
    [JsonPropertyName("stage")]
    public required Stage Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every card in the stage; <c>cards</c> holds up to 100
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("cards")]
    public required IReadOnlyList<FinderPipelineCard> Cards
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Column? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stage.ValueEquals(other.Stage)
            && Count.ValueEquals(other.Count)
            && Cards.ValueEquals(other.Cards)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stage);
        hash.AddValue(Count);
        hash.AddValue(Cards);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
