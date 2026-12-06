using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the PostV1WebhookEndpointsByIdRotateSecret operation.
/// </summary>
public sealed record PostV1WebhookEndpointsByIdRotateSecretRequest
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whe_")]
    public required string Id { get; init; }
}
