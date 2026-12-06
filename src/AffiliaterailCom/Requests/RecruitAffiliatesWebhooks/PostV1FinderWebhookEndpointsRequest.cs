using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the PostV1FinderWebhookEndpoints operation.
/// </summary>
public sealed record PostV1FinderWebhookEndpointsRequest
{
    public required FinderWebhookEndpointCreate Body { get; init; }
}
