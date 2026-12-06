using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.WebhookEndpoints;

/// <summary>
/// The inputs of the GetV1WebhookEndpoints operation.
/// </summary>
public sealed record GetV1WebhookEndpointsRequest
{
    /// <summary>
    /// Required on every list
    /// </summary>
    public required string ProgramId { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// Object id; returns the page after it (older)
    /// </summary>
    public string? StartingAfter { get; init; }

    /// <summary>
    /// Object id; returns the page before it (newer)
    /// </summary>
    public string? EndingBefore { get; init; }

    /// <summary>
    /// No relations on this resource
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
