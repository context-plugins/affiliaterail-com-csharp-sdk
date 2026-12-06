using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsByIdNotes operation.
/// </summary>
public sealed record PostV1FinderProspectsByIdNotesRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }

    public required FinderNoteCreate Body { get; init; }
}
