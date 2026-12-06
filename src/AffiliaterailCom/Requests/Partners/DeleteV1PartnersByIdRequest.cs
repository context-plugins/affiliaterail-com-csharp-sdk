using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the DeleteV1PartnersById operation.
/// </summary>
public sealed record DeleteV1PartnersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?part_")]
    public required string Id { get; init; }
}
