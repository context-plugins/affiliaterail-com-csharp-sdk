using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Commissions;

/// <summary>
/// The inputs of the PostV1CommissionsByIdApprove operation.
/// </summary>
public sealed record PostV1CommissionsByIdApproveRequest
{
    /// <summary>
    /// Prefixed id (<c>com_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?com_")]
    public required string Id { get; init; }

    public CommissionDecision? Body { get; init; }
}
