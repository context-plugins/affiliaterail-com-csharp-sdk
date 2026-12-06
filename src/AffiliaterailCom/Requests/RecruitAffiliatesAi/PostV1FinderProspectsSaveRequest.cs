using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderProspectsSave operation.
/// </summary>
public sealed record PostV1FinderProspectsSaveRequest
{
    public required FinderProspectSave Body { get; init; }
}
