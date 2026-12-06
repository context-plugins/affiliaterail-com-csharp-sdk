using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderLists operation.
/// </summary>
public sealed record PostV1FinderListsRequest
{
    public required FinderListCreate Body { get; init; }
}
