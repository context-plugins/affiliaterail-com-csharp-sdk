using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderPipelineCard
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("prospect_id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string ProspectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("channel")]
    public required Channel Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("stage")]
    public required Stage Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("assignee_user_id")]
    public required string? AssigneeUserId { get; init; }

    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("deal")]
    public required Deal? Deal { get; init; }

    [JsonPropertyName("campaign_id")]
    public required string? CampaignId { get; init; }

    /// <summary>
    /// The lane the card sits in inside its stage, from <c>GET /lanes</c>, or null for the stage's main column
    /// </summary>
    [JsonPropertyName("lane_id")]
    public required string? LaneId { get; init; }

    /// <summary>
    /// The follow-up date a teammate set, <c>YYYY-MM-DD</c>, or null. The card shows as due from the start of that day (UTC).
    /// </summary>
    [JsonPropertyName("follow_up_on")]
    public required string? FollowUpOn { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderPipelineCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProspectId.ValueEquals(other.ProspectId)
            && Name.ValueEquals(other.Name)
            && Channel.ValueEquals(other.Channel)
            && Url.ValueEquals(other.Url)
            && Stage.ValueEquals(other.Stage)
            && AssigneeUserId.ValueEquals(other.AssigneeUserId)
            && Tags.ValueEquals(other.Tags)
            && Deal.ValueEquals(other.Deal)
            && CampaignId.ValueEquals(other.CampaignId)
            && LaneId.ValueEquals(other.LaneId)
            && FollowUpOn.ValueEquals(other.FollowUpOn)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProspectId);
        hash.AddValue(Name);
        hash.AddValue(Channel);
        hash.AddValue(Url);
        hash.AddValue(Stage);
        hash.AddValue(AssigneeUserId);
        hash.AddValue(Tags);
        hash.AddValue(Deal);
        hash.AddValue(CampaignId);
        hash.AddValue(LaneId);
        hash.AddValue(FollowUpOn);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
