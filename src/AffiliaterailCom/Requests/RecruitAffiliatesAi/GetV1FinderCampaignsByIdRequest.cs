using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderCampaignsById operation.
/// </summary>
public sealed record GetV1FinderCampaignsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fca_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fca_")]
    public required string Id { get; init; }
}
