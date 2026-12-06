using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderPipeline operation.
/// </summary>
public sealed record GetV1FinderPipelineRequest
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    public Channel? Channel { get; init; }

    [StringLength(2, MinimumLength = 2)]
    public string? Country { get; init; }

    /// <summary>
    /// A user id, or <c>unassigned</c>
    /// </summary>
    public string? Assignee { get; init; }

    /// <summary>
    /// Prefixed id (<c>fls_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fls_")]
    public string? ListId { get; init; }

    [MaxLength(40)]
    public string? Tag { get; init; }
}
