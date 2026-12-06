using System;
using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderActivity operation.
/// </summary>
public sealed record GetV1FinderActivityRequest
{
    /// <summary>
    /// Which brand. Defaults to the organization's oldest.
    /// </summary>
    [RegularExpression("^(sample_)?fbr_")]
    public string? BrandId { get; init; }

    /// <summary>
    /// Only this kind of line, like <c>note.added</c>. Send several separated by commas.
    /// </summary>
    public string? Verb { get; init; }

    /// <summary>
    /// One teammate's <c>id</c> from <c>GET /team</c>, or <c>system</c> for what the product did on its own
    /// </summary>
    public string? Actor { get; init; }

    /// <summary>
    /// One prospect's lines
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public string? ProspectId { get; init; }

    /// <summary>
    /// Only lines from this time on, ISO 8601
    /// </summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
