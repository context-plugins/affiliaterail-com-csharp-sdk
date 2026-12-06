using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the PostV1CampaignsByIdSend operation.
/// </summary>
public sealed record PostV1CampaignsByIdSendRequest
{
    [RegularExpression("^(sample_)?camp_")]
    public required string Id { get; init; }

    public required CampaignSend Body { get; init; }
}
