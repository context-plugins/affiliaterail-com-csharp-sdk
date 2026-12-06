using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderAsk operation.
/// </summary>
public sealed record PostV1FinderAskRequest
{
    public required FinderAskCreate Body { get; init; }
}
