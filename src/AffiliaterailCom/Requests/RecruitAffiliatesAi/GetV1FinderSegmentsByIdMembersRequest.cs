using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderSegmentsByIdMembers operation.
/// </summary>
public sealed record GetV1FinderSegmentsByIdMembersRequest
{
    /// <summary>
    /// Prefixed id (<c>fseg_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fseg_")]
    public required string Id { get; init; }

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
