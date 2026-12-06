using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Customers;

/// <summary>
/// The inputs of the GetV1CustomersById operation.
/// </summary>
public sealed record GetV1CustomersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cus_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, referral, link
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
