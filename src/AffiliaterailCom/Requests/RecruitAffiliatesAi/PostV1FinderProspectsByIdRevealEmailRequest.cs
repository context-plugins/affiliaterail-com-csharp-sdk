using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsByIdRevealEmail operation.
/// </summary>
public sealed record PostV1FinderProspectsByIdRevealEmailRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string Id { get; init; }
}
