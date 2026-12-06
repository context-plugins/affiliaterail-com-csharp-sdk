using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.Reports;

/// <summary>
/// The inputs of the GetV1Reports operation.
/// </summary>
public sealed record GetV1ReportsRequest
{
    public required string ProgramId { get; init; }

    public Dimension Dimension { get; init; } = Dimension.Partner;

    /// <summary>
    /// ISO date, inclusive. Defaults to twelve months back.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// ISO date, inclusive. Defaults to now.
    /// </summary>
    public string? To { get; init; }

    public string? PartnerId { get; init; }

    public string? GroupId { get; init; }

    public string? TagId { get; init; }

    /// <summary>
    /// Bucket size for the period dimension
    /// </summary>
    public Granularity Granularity { get; init; } = Granularity.Month;

    /// <summary>
    /// <c>previous_period</c> (the default) returns the preceding window and the delta in the same response
    /// </summary>
    public Compare Compare { get; init; } = Compare.PreviousPeriod;
}
