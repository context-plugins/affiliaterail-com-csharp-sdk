using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderSearches operation.
/// </summary>
public sealed record PostV1FinderSearchesRequest
{
    public required FinderSearchCreate Body { get; init; }
}
