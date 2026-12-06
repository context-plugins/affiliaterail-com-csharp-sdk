using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Coupons;

/// <summary>
/// The inputs of the GetV1Coupons operation.
/// </summary>
public sealed record GetV1CouponsRequest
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
    /// Relations to embed: partner, group
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats
    /// </summary>
    public Include? Include { get; init; }

    public string? PartnerId { get; init; }
}
