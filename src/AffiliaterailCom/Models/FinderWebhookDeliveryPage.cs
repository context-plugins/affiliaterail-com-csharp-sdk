using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderWebhookDeliveryPage
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<FinderWebhookDelivery> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when <c>next_cursor</c> fetches more
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Every object matching the filters, ignoring the cursor
    /// </summary>
    [JsonPropertyName("total_count")]
    public required int TotalCount { get; init; }

    /// <summary>
    /// Pass as <c>cursor</c> with the same filters to get the next page. Null on the last page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderWebhookDeliveryPage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data)
            && HasMore.ValueEquals(other.HasMore)
            && TotalCount.ValueEquals(other.TotalCount)
            && NextCursor.ValueEquals(other.NextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);
        hash.AddValue(HasMore);
        hash.AddValue(TotalCount);
        hash.AddValue(NextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
