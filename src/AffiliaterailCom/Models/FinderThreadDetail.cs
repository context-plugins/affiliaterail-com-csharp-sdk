using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderThreadDetail
{
    /// <summary>
    /// Prefixed id (<c>fth_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fth_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_thread";

    /// <summary>
    /// The matched prospect, or null when the reply matches nobody yet
    /// </summary>
    [JsonPropertyName("prospect_id")]
    public required string? ProspectId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("inbox_id")]
    public required string? InboxId { get; init; }

    [JsonPropertyName("inbox_address")]
    public required string InboxAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Null once the 30-day mail expiry has cleared it
    /// </summary>
    [JsonPropertyName("subject")]
    public required string? Subject { get; init; }

    /// <summary>
    /// What their latest message was: <c>positive</c>, <c>question</c>, <c>not_now</c>, <c>negative</c>, <c>wrong_person</c> or <c>angry</c>. Null if they haven't written.
    /// </summary>
    [JsonPropertyName("reply_kind")]
    public required string? ReplyKind { get; init; }

    [JsonPropertyName("last_direction")]
    public required LastDirection? LastDirection { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("last_message_at")]
    public required DateTimeOffset? LastMessageAt { get; init; }

    [JsonPropertyName("message_count")]
    public required int MessageCount { get; init; }

    [JsonPropertyName("needs_reply")]
    public required bool NeedsReply { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("snoozed_until")]
    public required DateTimeOffset? SnoozedUntil { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("handled_at")]
    public required DateTimeOffset? HandledAt { get; init; }

    [JsonPropertyName("stage")]
    public required Stage? Stage { get; init; }

    [JsonPropertyName("owner_user_id")]
    public required string? OwnerUserId { get; init; }

    [JsonPropertyName("campaign_id")]
    public required string? CampaignId { get; init; }

    /// <summary>
    /// Oldest first. The API never returns message bodies: read them in the Mailroom.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<FinderThreadMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderThreadDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && ProspectId.ValueEquals(other.ProspectId)
            && Name.ValueEquals(other.Name)
            && InboxId.ValueEquals(other.InboxId)
            && InboxAddress.ValueEquals(other.InboxAddress)
            && Subject.ValueEquals(other.Subject)
            && ReplyKind.ValueEquals(other.ReplyKind)
            && LastDirection.ValueEquals(other.LastDirection)
            && LastMessageAt.ValueEquals(other.LastMessageAt)
            && MessageCount.ValueEquals(other.MessageCount)
            && NeedsReply.ValueEquals(other.NeedsReply)
            && SnoozedUntil.ValueEquals(other.SnoozedUntil)
            && HandledAt.ValueEquals(other.HandledAt)
            && Stage.ValueEquals(other.Stage)
            && OwnerUserId.ValueEquals(other.OwnerUserId)
            && CampaignId.ValueEquals(other.CampaignId)
            && Messages.ValueEquals(other.Messages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(ProspectId);
        hash.AddValue(Name);
        hash.AddValue(InboxId);
        hash.AddValue(InboxAddress);
        hash.AddValue(Subject);
        hash.AddValue(ReplyKind);
        hash.AddValue(LastDirection);
        hash.AddValue(LastMessageAt);
        hash.AddValue(MessageCount);
        hash.AddValue(NeedsReply);
        hash.AddValue(SnoozedUntil);
        hash.AddValue(HandledAt);
        hash.AddValue(Stage);
        hash.AddValue(OwnerUserId);
        hash.AddValue(CampaignId);
        hash.AddValue(Messages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
