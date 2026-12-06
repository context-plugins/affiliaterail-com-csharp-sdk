using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Commissions;

/// <summary>
/// The inputs of the PostV1CommissionsByIdReject operation.
/// </summary>
public sealed record PostV1CommissionsByIdRejectRequest
{
    /// <summary>
    /// Prefixed id (<c>com_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?com_")]
    public required string Id { get; init; }

    public required CommissionReject Body { get; init; }
}
