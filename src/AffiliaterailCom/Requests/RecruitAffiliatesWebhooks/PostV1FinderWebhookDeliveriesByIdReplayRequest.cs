using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the PostV1FinderWebhookDeliveriesByIdReplay operation.
/// </summary>
public sealed record PostV1FinderWebhookDeliveriesByIdReplayRequest
{
    /// <summary>
    /// Prefixed id (<c>fwd_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fwd_")]
    public required string Id { get; init; }
}
