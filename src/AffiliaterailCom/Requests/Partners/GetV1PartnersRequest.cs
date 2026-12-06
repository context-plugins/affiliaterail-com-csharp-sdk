using AffiliaterailCom.Models.AnyOf;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the GetV1Partners operation.
/// </summary>
public sealed record GetV1PartnersRequest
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
    /// Relations to embed: group
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats, tags
    /// </summary>
    public Include? Include { get; init; }

    public StatusPending? Status { get; init; }

    public string? GroupId { get; init; }

    public string? Email { get; init; }

    public string? Handle { get; init; }

    public string? Search { get; init; }
}
