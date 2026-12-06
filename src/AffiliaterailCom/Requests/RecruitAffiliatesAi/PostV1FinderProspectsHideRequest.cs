using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsHide operation.
/// </summary>
public sealed record PostV1FinderProspectsHideRequest
{
    public required FinderProspectHide Body { get; init; }
}
