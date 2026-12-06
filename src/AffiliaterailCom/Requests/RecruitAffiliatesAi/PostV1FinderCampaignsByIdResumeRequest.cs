using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderCampaignsByIdResume operation.
/// </summary>
public sealed record PostV1FinderCampaignsByIdResumeRequest
{
    /// <summary>
    /// Prefixed id (<c>fca_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fca_")]
    public required string Id { get; init; }
}
