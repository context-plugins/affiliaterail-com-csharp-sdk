using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the PostV1FinderWebhookEndpointsByIdTest operation.
/// </summary>
public sealed record PostV1FinderWebhookEndpointsByIdTestRequest
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }

    public FinderWebhookTest? Body { get; init; }
}
