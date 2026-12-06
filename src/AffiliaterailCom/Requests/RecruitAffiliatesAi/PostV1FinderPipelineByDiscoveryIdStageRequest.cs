using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderPipelineByDiscoveryIdStage operation.
/// </summary>
public sealed record PostV1FinderPipelineByDiscoveryIdStageRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string DiscoveryId { get; init; }

    public required FinderStageChange Body { get; init; }
}
