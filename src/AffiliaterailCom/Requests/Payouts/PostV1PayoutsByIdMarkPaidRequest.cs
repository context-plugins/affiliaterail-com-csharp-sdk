using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Payouts;

/// <summary>
/// The inputs of the PostV1PayoutsByIdMarkPaid operation.
/// </summary>
public sealed record PostV1PayoutsByIdMarkPaidRequest
{
    /// <summary>
    /// Prefixed id (<c>pyt_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?pyt_")]
    public required string Id { get; init; }

    public PayoutMarkPaid? Body { get; init; }
}
