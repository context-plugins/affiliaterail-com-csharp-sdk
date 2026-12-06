using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models;

/// <summary>
/// The filters the question set. Only what the question said or plainly meant
/// </summary>
public record Understood
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topic")]
    public string? Topic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public string? Language { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("types")]
    public IReadOnlyList<string>? Types { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("network")]
    public string? Network { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_to_brand_work")]
    public bool? OpenToBrandWork { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotes_rival")]
    public bool? PromotesRival { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions_brand")]
    public bool? MentionsBrand { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("posted_within_days")]
    public int? PostedWithinDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience_min")]
    public int? AudienceMin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience_max")]
    public int? AudienceMax { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_email")]
    public bool? HasEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coupon_sites")]
    public bool? CouponSites { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Understood? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Topic.ValueEquals(other.Topic)
            && Country.ValueEquals(other.Country)
            && Language.ValueEquals(other.Language)
            && Types.ValueEquals(other.Types)
            && Network.ValueEquals(other.Network)
            && OpenToBrandWork.ValueEquals(other.OpenToBrandWork)
            && PromotesRival.ValueEquals(other.PromotesRival)
            && MentionsBrand.ValueEquals(other.MentionsBrand)
            && PostedWithinDays.ValueEquals(other.PostedWithinDays)
            && AudienceMin.ValueEquals(other.AudienceMin)
            && AudienceMax.ValueEquals(other.AudienceMax)
            && HasEmail.ValueEquals(other.HasEmail)
            && CouponSites.ValueEquals(other.CouponSites)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Topic);
        hash.AddValue(Country);
        hash.AddValue(Language);
        hash.AddValue(Types);
        hash.AddValue(Network);
        hash.AddValue(OpenToBrandWork);
        hash.AddValue(PromotesRival);
        hash.AddValue(MentionsBrand);
        hash.AddValue(PostedWithinDays);
        hash.AddValue(AudienceMin);
        hash.AddValue(AudienceMax);
        hash.AddValue(HasEmail);
        hash.AddValue(CouponSites);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
