using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

/// <summary>
/// The inputs of the GetV1FinderWebhookEndpointsByIdDeliveries operation.
/// </summary>
public sealed record GetV1FinderWebhookEndpointsByIdDeliveriesRequest
{
    /// <summary>
    /// Prefixed id (<c>fwe_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fwe_")]
    public required string Id { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
