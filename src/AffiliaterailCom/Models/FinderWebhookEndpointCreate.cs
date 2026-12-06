using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderWebhookEndpointCreate
{
    /// <summary>
    /// A public https:// address
    /// </summary>
    [JsonPropertyName("url")]
    [StringLength(2048, MinimumLength = 1)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public KindFinderWebhookEndpointCreate? Kind { get; init; } = KindFinderWebhookEndpointCreate.Webhook;

    /// <summary>
    /// Event names from the catalogue on the webhooks docs page. Leave empty for every event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_types")]
    [MaxLength(100)]
    public IReadOnlyList<string>? EventTypes { get; init; }

    /// <summary>
    /// false makes a test endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("livemode")]
    public bool? Livemode { get; init; } = true;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderWebhookEndpointCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && Kind.ValueEquals(other.Kind)
            && EventTypes.ValueEquals(other.EventTypes)
            && Livemode.ValueEquals(other.Livemode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(Kind);
        hash.AddValue(EventTypes);
        hash.AddValue(Livemode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
