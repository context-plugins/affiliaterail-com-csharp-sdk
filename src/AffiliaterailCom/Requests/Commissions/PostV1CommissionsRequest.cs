using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Commissions;

/// <summary>
/// The inputs of the PostV1Commissions operation.
/// </summary>
public sealed record PostV1CommissionsRequest
{
    public required CommissionCreate Body { get; init; }
}
