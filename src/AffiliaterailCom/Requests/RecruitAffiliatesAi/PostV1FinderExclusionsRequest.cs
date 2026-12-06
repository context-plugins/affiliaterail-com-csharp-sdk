using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderExclusions operation.
/// </summary>
public sealed record PostV1FinderExclusionsRequest
{
    public required FinderExclusionCreate Body { get; init; }
}
