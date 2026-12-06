using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Payouts;

/// <summary>
/// The inputs of the GetV1PayoutsById operation.
/// </summary>
public sealed record GetV1PayoutsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>pyt_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?pyt_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, batch
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
