using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the DeleteV1WebhookEndpointsById operation.
/// </summary>
public sealed record DeleteV1WebhookEndpointsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whe_")]
    public required string Id { get; init; }
}
