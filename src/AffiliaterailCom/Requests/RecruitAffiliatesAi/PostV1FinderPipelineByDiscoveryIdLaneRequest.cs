using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderPipelineByDiscoveryIdLane operation.
/// </summary>
public sealed record PostV1FinderPipelineByDiscoveryIdLaneRequest
{
    /// <summary>
    /// Prefixed id (<c>fdi_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdi_")]
    public required string DiscoveryId { get; init; }

    public required FinderLanePlacement Body { get; init; }
}
