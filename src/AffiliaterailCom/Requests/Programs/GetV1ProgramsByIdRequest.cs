using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Programs;

/// <summary>
/// The inputs of the GetV1ProgramsById operation.
/// </summary>
public sealed record GetV1ProgramsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?prg_")]
    public required string Id { get; init; }

    /// <summary>
    /// No relations on this resource
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats
    /// </summary>
    public IncludeGetV1ProgramsById? Include { get; init; }
}
