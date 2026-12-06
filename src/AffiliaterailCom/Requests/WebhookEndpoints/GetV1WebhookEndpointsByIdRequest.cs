using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the GetV1WebhookEndpointsById operation.
/// </summary>
public sealed record GetV1WebhookEndpointsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>whe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whe_")]
    public required string Id { get; init; }
}
