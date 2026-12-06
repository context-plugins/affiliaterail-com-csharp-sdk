using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderSearchesById operation.
/// </summary>
public sealed record GetV1FinderSearchesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fsc_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fsc_")]
    public required string Id { get; init; }
}
