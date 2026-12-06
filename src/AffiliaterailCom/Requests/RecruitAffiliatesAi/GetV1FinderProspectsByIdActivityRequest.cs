using System;
using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderProspectsByIdActivity operation.
/// </summary>
public sealed record GetV1FinderProspectsByIdActivityRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }

    /// <summary>
    /// Only this kind of line, like <c>note.added</c>. Send several separated by commas.
    /// </summary>
    public string? Verb { get; init; }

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
