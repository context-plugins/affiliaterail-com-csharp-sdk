using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderProspects operation.
/// </summary>
public sealed record GetV1FinderProspectsRequest
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// Default <c>discover</c>: matches scoring 60 and over, not saved-away, not hidden
    /// </summary>
    public View? View { get; init; }

    public Channel? Channel { get; init; }

    public Fit? Fit { get; init; }

    /// <summary>
    /// Matches a name, domain or handle
    /// </summary>
    [MaxLength(80)]
    public string? Search { get; init; }

    [StringLength(2, MinimumLength = 2)]
    public string? Country { get; init; }

    [StringLength(2, MinimumLength = 2)]
    public string? Language { get; init; }

    /// <summary>
    /// Only prospects whose content names this competitor
    /// </summary>
    [MaxLength(80)]
    public string? Competitor { get; init; }

    public Stage? Stage { get; init; }

    public HasEmail? HasEmail { get; init; }

    /// <summary>
    /// A user id, or <c>unassigned</c>
    /// </summary>
    public string? Assignee { get; init; }

    /// <summary>
    /// Prefixed id (<c>fls_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fls_")]
    public string? ListId { get; init; }

    /// <summary>
    /// Default <c>fit</c>: best score first
    /// </summary>
    public Sort? Sort { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
