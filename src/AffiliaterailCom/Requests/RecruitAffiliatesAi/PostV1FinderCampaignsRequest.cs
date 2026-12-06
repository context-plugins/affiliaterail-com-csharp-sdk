using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderCampaigns operation.
/// </summary>
public sealed record PostV1FinderCampaignsRequest
{
    public required FinderCampaignCreate Body { get; init; }
}
