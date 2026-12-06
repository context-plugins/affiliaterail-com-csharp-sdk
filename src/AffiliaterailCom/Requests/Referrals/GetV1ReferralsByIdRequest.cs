using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Referrals;

/// <summary>
/// The inputs of the GetV1ReferralsById operation.
/// </summary>
public sealed record GetV1ReferralsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>ref_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?ref_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, link
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
