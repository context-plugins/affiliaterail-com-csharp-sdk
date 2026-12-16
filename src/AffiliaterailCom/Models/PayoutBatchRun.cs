using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record PayoutBatchRun
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "payout_batch_run";

    [JsonPropertyName("batches")]
    public required IReadOnlyList<PayoutBatch> Batches
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("created")]
    public required IReadOnlyList<Created> Created
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("upgraded")]
    public required IReadOnlyList<string> Upgraded
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("refreshed")]
    public required IReadOnlyList<string> Refreshed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("skipped")]
    public required IReadOnlyList<Skipped> Skipped
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PayoutBatchRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Batches.ValueEquals(other.Batches)
            && Created.ValueEquals(other.Created)
            && Upgraded.ValueEquals(other.Upgraded)
            && Refreshed.ValueEquals(other.Refreshed)
            && Skipped.ValueEquals(other.Skipped)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Batches);
        hash.AddValue(Created);
        hash.AddValue(Upgraded);
        hash.AddValue(Refreshed);
        hash.AddValue(Skipped);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
