using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Models;

public record FinderProspectDetail
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [JsonPropertyName("id")]
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonInclude]
    [JsonPropertyName("object")]
    public string Object { get; private init; } = "finder_prospect";

    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [JsonPropertyName("brand_id")]
    [RegularExpression("^(sample_)?fbr_")]
    public required string BrandId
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

    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The domain, or the YouTube channel id
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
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

    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    [JsonPropertyName("country")]
    public required string? Country { get; init; }

    [JsonPropertyName("language")]
    public required string? Language { get; init; }

    /// <summary>
    /// 0 to 100. Null on YouTube rows until the YouTube score is switched on.
    /// </summary>
    [JsonPropertyName("score")]
    public required int? Score { get; init; }

    [JsonPropertyName("fit")]
    public required Fit? Fit { get; init; }

    [JsonPropertyName("fit_label")]
    public required string? FitLabel { get; init; }

    [JsonPropertyName("metrics")]
    public required IReadOnlyList<FinderMetric> Metrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("evidence")]
    public required IReadOnlyList<FinderEvidence> Evidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("is_new")]
    public required bool IsNew { get; init; }

    [JsonPropertyName("saved")]
    public required bool Saved { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("saved_at")]
    public required DateTimeOffset? SavedAt { get; init; }

    [JsonPropertyName("hidden")]
    public required bool Hidden { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("hidden_at")]
    public required DateTimeOffset? HiddenAt { get; init; }

    [JsonPropertyName("hide_reason")]
    public required HideReason? HideReason { get; init; }

    [JsonPropertyName("stage")]
    public required Stage? Stage { get; init; }

    [JsonPropertyName("assignee_user_id")]
    public required string? AssigneeUserId { get; init; }

    [JsonPropertyName("list_ids")]
    public required IReadOnlyList<string> ListIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("note")]
    public required string? Note { get; init; }

    /// <summary>
    /// Revealed address. Always null on a row marked do not contact.
    /// </summary>
    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    [JsonPropertyName("email_verification")]
    public required string? EmailVerification { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("email_revealed_at")]
    public required DateTimeOffset? EmailRevealedAt { get; init; }

    [JsonPropertyName("do_not_contact")]
    public required DoNotContact? DoNotContact { get; init; }

    [JsonPropertyName("deal")]
    public required Deal? Deal { get; init; }

    /// <summary>
    /// The follow-up date a teammate set, <c>YYYY-MM-DD</c>, or null. The card shows as due from the start of that day (UTC).
    /// </summary>
    [JsonPropertyName("follow_up_on")]
    public required string? FollowUpOn { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("last_seen_at")]
    public required DateTimeOffset? LastSeenAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO-8601, UTC
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The lists this prospect is on
    /// </summary>
    [JsonPropertyName("lists")]
    public required IReadOnlyList<ListModel> Lists
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinderProspectDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Object.ValueEquals(other.Object)
            && BrandId.ValueEquals(other.BrandId)
            && Channel.ValueEquals(other.Channel)
            && Source.ValueEquals(other.Source)
            && Key.ValueEquals(other.Key)
            && Name.ValueEquals(other.Name)
            && Url.ValueEquals(other.Url)
            && Country.ValueEquals(other.Country)
            && Language.ValueEquals(other.Language)
            && Score.ValueEquals(other.Score)
            && Fit.ValueEquals(other.Fit)
            && FitLabel.ValueEquals(other.FitLabel)
            && Metrics.ValueEquals(other.Metrics)
            && Evidence.ValueEquals(other.Evidence)
            && IsNew.ValueEquals(other.IsNew)
            && Saved.ValueEquals(other.Saved)
            && SavedAt.ValueEquals(other.SavedAt)
            && Hidden.ValueEquals(other.Hidden)
            && HiddenAt.ValueEquals(other.HiddenAt)
            && HideReason.ValueEquals(other.HideReason)
            && Stage.ValueEquals(other.Stage)
            && AssigneeUserId.ValueEquals(other.AssigneeUserId)
            && ListIds.ValueEquals(other.ListIds)
            && Tags.ValueEquals(other.Tags)
            && Note.ValueEquals(other.Note)
            && Email.ValueEquals(other.Email)
            && EmailVerification.ValueEquals(other.EmailVerification)
            && EmailRevealedAt.ValueEquals(other.EmailRevealedAt)
            && DoNotContact.ValueEquals(other.DoNotContact)
            && Deal.ValueEquals(other.Deal)
            && FollowUpOn.ValueEquals(other.FollowUpOn)
            && LastSeenAt.ValueEquals(other.LastSeenAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Lists.ValueEquals(other.Lists)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Object);
        hash.AddValue(BrandId);
        hash.AddValue(Channel);
        hash.AddValue(Source);
        hash.AddValue(Key);
        hash.AddValue(Name);
        hash.AddValue(Url);
        hash.AddValue(Country);
        hash.AddValue(Language);
        hash.AddValue(Score);
        hash.AddValue(Fit);
        hash.AddValue(FitLabel);
        hash.AddValue(Metrics);
        hash.AddValue(Evidence);
        hash.AddValue(IsNew);
        hash.AddValue(Saved);
        hash.AddValue(SavedAt);
        hash.AddValue(Hidden);
        hash.AddValue(HiddenAt);
        hash.AddValue(HideReason);
        hash.AddValue(Stage);
        hash.AddValue(AssigneeUserId);
        hash.AddValue(ListIds);
        hash.AddValue(Tags);
        hash.AddValue(Note);
        hash.AddValue(Email);
        hash.AddValue(EmailVerification);
        hash.AddValue(EmailRevealedAt);
        hash.AddValue(DoNotContact);
        hash.AddValue(Deal);
        hash.AddValue(FollowUpOn);
        hash.AddValue(LastSeenAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Lists);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
