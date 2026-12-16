using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderWebhookEndpointWithSecret
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_webhook_endpoint";

    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>slack</c> sends a Slack message to a Slack incoming webhook address instead of signed JSON
    /// </summary>
    [JsonPropertyName("kind")]
    public required KindAffiliaterailComRecruitAffiliatesWebhooksApi Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The events this endpoint gets. Empty means every event.
    /// </summary>
    [JsonPropertyName("event_types")]
    public required IReadOnlyList<string> EventTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// false for a test endpoint, which only gets test events
    /// </summary>
    [JsonPropertyName("livemode")]
    public required bool Livemode { get; init; }

    /// <summary>
    /// After a rotation, when the old secret stops signing. Null when only one secret is live.
    /// </summary>
    [JsonPropertyName("previous_secret_expires_at")]
    public required DateTimeOffset? PreviousSecretExpiresAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The signing secret. Shown here once, and never again. Keep it somewhere safe.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderWebhookEndpointWithSecret? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && Url.ValueEquals(other.Url)
            && Kind.ValueEquals(other.Kind)
            && EventTypes.ValueEquals(other.EventTypes)
            && Enabled.ValueEquals(other.Enabled)
            && Livemode.ValueEquals(other.Livemode)
            && PreviousSecretExpiresAt.ValueEquals(other.PreviousSecretExpiresAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Secret.ValueEquals(other.Secret)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(Url);
        hash.AddValue(Kind);
        hash.AddValue(EventTypes);
        hash.AddValue(Enabled);
        hash.AddValue(Livemode);
        hash.AddValue(PreviousSecretExpiresAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(Secret);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
