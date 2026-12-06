using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

public record FinderProspectUpdate
{
    /// <summary>
    /// A teammate's user id, or null for nobody
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignee_user_id")]
    public string? AssigneeUserId { get; init; }

    /// <summary>
    /// Replaces the tags. At most 12, each up to 40 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(12)]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// Adds a note to the prospect's thread, from whoever made the key. An empty note or null changes nothing. <c>POST /prospects/{id}/notes</c> does the same and lets you pick the author.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    [MaxLength(5000)]
    public string? Note { get; init; }

    /// <summary>
    /// Marks this person do not contact across the organization. Lifting the mark is done in the app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("do_not_contact")]
    public DoNotContactFinderProspectUpdate? DoNotContact { get; init; }

    /// <summary>
    /// A follow-up date, <c>YYYY-MM-DD</c>, or null to clear it. Saved prospects only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("follow_up_on")]
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2}$")]
    public string? FollowUpOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderProspectUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssigneeUserId.ValueEquals(other.AssigneeUserId)
            && Tags.ValueEquals(other.Tags)
            && Note.ValueEquals(other.Note)
            && DoNotContact.ValueEquals(other.DoNotContact)
            && FollowUpOn.ValueEquals(other.FollowUpOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssigneeUserId);
        hash.AddValue(Tags);
        hash.AddValue(Note);
        hash.AddValue(DoNotContact);
        hash.AddValue(FollowUpOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
