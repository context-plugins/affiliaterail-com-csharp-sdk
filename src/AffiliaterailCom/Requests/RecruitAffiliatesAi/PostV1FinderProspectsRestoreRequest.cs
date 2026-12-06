using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsRestore operation.
/// </summary>
public sealed record PostV1FinderProspectsRestoreRequest
{
    public required FinderProspectRestore Body { get; init; }
}
