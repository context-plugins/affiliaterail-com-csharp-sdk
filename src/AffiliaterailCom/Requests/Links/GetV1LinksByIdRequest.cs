using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Links;

/// <summary>
/// The inputs of the GetV1LinksById operation.
/// </summary>
public sealed record GetV1LinksByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?lnk_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats
    /// </summary>
    public Include? Include { get; init; }
}
