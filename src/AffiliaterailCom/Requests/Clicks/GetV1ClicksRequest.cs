using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Clicks;

/// <summary>
/// The inputs of the GetV1Clicks operation.
/// </summary>
public sealed record GetV1ClicksRequest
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
    /// Relations to embed: partner, link, referral
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }

    public string? PartnerId { get; init; }

    public string? LinkId { get; init; }

    public string? ReferralId { get; init; }
}
