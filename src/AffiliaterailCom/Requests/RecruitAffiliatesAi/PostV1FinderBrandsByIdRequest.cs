using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderBrandsById operation.
/// </summary>
public sealed record PostV1FinderBrandsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public required string Id { get; init; }

    public required FinderBrandUpdate Body { get; init; }
}
