using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Coupons;

/// <summary>
/// The inputs of the DeleteV1CouponsById operation.
/// </summary>
public sealed record DeleteV1CouponsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cpn_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cpn_")]
    public required string Id { get; init; }
}
