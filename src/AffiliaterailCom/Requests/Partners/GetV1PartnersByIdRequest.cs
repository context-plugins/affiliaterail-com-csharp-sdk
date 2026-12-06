using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the GetV1PartnersById operation.
/// </summary>
public sealed record GetV1PartnersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?part_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: group
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats, tags
    /// </summary>
    public Include? Include { get; init; }
}
