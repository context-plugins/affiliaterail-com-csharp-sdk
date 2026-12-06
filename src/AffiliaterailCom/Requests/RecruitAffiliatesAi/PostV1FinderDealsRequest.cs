using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderDeals operation.
/// </summary>
public sealed record PostV1FinderDealsRequest
{
    public required FinderDealCreate Body { get; init; }
}
