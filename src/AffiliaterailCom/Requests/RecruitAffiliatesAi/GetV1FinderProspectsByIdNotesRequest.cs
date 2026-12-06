using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderProspectsByIdNotes operation.
/// </summary>
public sealed record GetV1FinderProspectsByIdNotesRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
