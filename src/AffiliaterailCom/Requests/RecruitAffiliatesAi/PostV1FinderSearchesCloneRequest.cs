using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderSearchesClone operation.
/// </summary>
public sealed record PostV1FinderSearchesCloneRequest
{
    public required FinderCloneSearchCreate Body { get; init; }
}
