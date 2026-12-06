using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderCreditsLedger operation.
/// </summary>
public sealed record GetV1FinderCreditsLedgerRequest
{
    public KindSearch? Kind { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
