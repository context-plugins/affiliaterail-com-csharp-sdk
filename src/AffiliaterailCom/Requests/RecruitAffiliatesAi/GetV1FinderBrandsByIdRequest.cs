using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderBrandsById operation.
/// </summary>
public sealed record GetV1FinderBrandsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fbr_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public required string Id { get; init; }
}
