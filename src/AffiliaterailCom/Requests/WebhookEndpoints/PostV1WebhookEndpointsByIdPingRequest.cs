using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the PostV1WebhookEndpointsByIdPing operation.
/// </summary>
public sealed record PostV1WebhookEndpointsByIdPingRequest
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whe_")]
    public required string Id { get; init; }

    public V1WebhookEndpointsPingRequest? Body { get; init; }
}
