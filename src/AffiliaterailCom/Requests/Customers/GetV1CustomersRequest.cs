using AffiliaterailCom.Models.AnyOf;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.Customers;

/// <summary>
/// The inputs of the GetV1Customers operation.
/// </summary>
public sealed record GetV1CustomersRequest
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
    /// Relations to embed: partner, referral, link
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }

    public string? PartnerId { get; init; }

    public StatusRefunded? Status { get; init; }

    public string? Email { get; init; }

    public string? ExternalCustomerId { get; init; }
}
