using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Coupons;

/// <summary>
/// The inputs of the PostV1CouponsById operation.
/// </summary>
public sealed record PostV1CouponsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cpn_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cpn_")]
    public required string Id { get; init; }

    public required CouponUpdate Body { get; init; }
}
