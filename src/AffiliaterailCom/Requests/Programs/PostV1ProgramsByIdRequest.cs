using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Programs;

/// <summary>
/// The inputs of the PostV1ProgramsById operation.
/// </summary>
public sealed record PostV1ProgramsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>prg_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?prg_")]
    public required string Id { get; init; }

    public required ProgramUpdate Body { get; init; }
}
