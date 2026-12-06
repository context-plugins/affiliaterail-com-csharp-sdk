using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Coupons;

/// <summary>
/// The inputs of the GetV1CouponsById operation.
/// </summary>
public sealed record GetV1CouponsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cpn_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cpn_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, group
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats
    /// </summary>
    public Include? Include { get; init; }
}
