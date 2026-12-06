using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the PostV1FinderWebhookEndpointsByIdRotateSecret operation.
/// </summary>
public sealed record PostV1FinderWebhookEndpointsByIdRotateSecretRequest
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }
}
