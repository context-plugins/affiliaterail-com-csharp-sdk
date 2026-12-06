using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderLanes operation.
/// </summary>
public sealed record GetV1FinderLanesRequest
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// Only this stage's lanes
    /// </summary>
    public StageGetV1FinderLanes? Stage { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
