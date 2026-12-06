using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderExclusions operation.
/// </summary>
public sealed record GetV1FinderExclusionsRequest
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
