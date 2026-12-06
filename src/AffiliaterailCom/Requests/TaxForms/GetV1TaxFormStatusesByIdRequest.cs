using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.TaxForms;

/// <summary>
/// The inputs of the GetV1TaxFormStatusesById operation.
/// </summary>
public sealed record GetV1TaxFormStatusesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>tax_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?tax_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
