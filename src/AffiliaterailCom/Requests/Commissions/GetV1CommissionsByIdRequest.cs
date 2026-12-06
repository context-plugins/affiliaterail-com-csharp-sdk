using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Commissions;

/// <summary>
/// The inputs of the GetV1CommissionsById operation.
/// </summary>
public sealed record GetV1CommissionsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>com_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?com_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, customer, sale, payout, rule
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
