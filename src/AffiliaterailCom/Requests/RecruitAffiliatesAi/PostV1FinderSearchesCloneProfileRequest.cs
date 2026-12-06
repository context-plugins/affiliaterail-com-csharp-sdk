using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderSearchesCloneProfile operation.
/// </summary>
public sealed record PostV1FinderSearchesCloneProfileRequest
{
    public required FinderCloneProfileCreate Body { get; init; }
}
