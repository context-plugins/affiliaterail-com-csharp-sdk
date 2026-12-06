using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderThreadsById operation.
/// </summary>
public sealed record GetV1FinderThreadsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fth_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fth_")]
    public required string Id { get; init; }
}
