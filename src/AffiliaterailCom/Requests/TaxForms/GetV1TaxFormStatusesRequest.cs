using AffiliaterailCom.Models.AnyOf;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.TaxForms;

/// <summary>
/// The inputs of the GetV1TaxFormStatuses operation.
/// </summary>
public sealed record GetV1TaxFormStatusesRequest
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
    /// Relations to embed: partner
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }

    public string? PartnerId { get; init; }

    public StatusAffiliaterailComTaxFormsApi? Status { get; init; }
}
