using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the GetV1CampaignsById operation.
/// </summary>
public sealed record GetV1CampaignsByIdRequest
{
    [RegularExpression("^(sample_)?camp_")]
    public required string Id { get; init; }

    public required string ProgramId { get; init; }
}
