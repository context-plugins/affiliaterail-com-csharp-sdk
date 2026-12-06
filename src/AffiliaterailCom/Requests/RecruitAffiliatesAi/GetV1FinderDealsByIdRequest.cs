using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderDealsById operation.
/// </summary>
public sealed record GetV1FinderDealsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fdl_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdl_")]
    public required string Id { get; init; }
}
