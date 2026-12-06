using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the PostV1WebhookDeliveriesByIdReplay operation.
/// </summary>
public sealed record PostV1WebhookDeliveriesByIdReplayRequest
{
    /// <summary>
    /// Prefixed id (<c>whd_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?whd_")]
    public required string Id { get; init; }
}
