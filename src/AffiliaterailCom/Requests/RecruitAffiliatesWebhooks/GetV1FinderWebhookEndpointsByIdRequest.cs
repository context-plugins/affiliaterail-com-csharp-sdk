using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the GetV1FinderWebhookEndpointsById operation.
/// </summary>
public sealed record GetV1FinderWebhookEndpointsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }
}
