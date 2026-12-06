using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Sales;

/// <summary>
/// The inputs of the GetV1SalesById operation.
/// </summary>
public sealed record GetV1SalesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?sale_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, customer
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
