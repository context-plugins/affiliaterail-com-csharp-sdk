using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the PostV1WebhookEndpointsById operation.
/// </summary>
public sealed record PostV1WebhookEndpointsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whe_")]
    public required string Id { get; init; }

    public required WebhookEndpointUpdate Body { get; init; }
}
