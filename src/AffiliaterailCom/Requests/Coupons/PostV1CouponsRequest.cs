using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Coupons;

/// <summary>
/// The inputs of the PostV1Coupons operation.
/// </summary>
public sealed record PostV1CouponsRequest
{
    public required CouponCreate Body { get; init; }
}
