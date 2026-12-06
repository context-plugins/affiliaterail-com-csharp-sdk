namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the GetV1Campaigns operation.
/// </summary>
public sealed record GetV1CampaignsRequest
{
    public required string ProgramId { get; init; }
}
