using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsById operation.
/// </summary>
public sealed record PostV1FinderProspectsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }

    public required FinderProspectUpdate Body { get; init; }
}
