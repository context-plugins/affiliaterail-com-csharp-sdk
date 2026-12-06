using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the PostV1WebhookEndpoints operation.
/// </summary>
public sealed record PostV1WebhookEndpointsRequest
{
    public required WebhookEndpointCreate Body { get; init; }
}
