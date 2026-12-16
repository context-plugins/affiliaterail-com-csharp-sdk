using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderSettings
{
    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_settings";

    [JsonPropertyName("plan")]
    public required string Plan
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("trial_ends_at")]
    public required DateTimeOffset? TrialEndsAt { get; init; }

    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    [JsonPropertyName("seats")]
    public required Seats Seats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inboxes")]
    public required IReadOnlyList<FinderInbox> Inboxes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Plan.ValueEquals(other.Plan)
            && TrialEndsAt.ValueEquals(other.TrialEndsAt)
            && Livemode.ValueEquals(other.Livemode)
            && Seats.ValueEquals(other.Seats)
            && Inboxes.ValueEquals(other.Inboxes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Plan);
        hash.AddValue(TrialEndsAt);
        hash.AddValue(Livemode);
        hash.AddValue(Seats);
        hash.AddValue(Inboxes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
