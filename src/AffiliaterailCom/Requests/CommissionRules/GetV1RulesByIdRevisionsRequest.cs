using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.CommissionRules;

/// <summary>
/// The inputs of the GetV1RulesByIdRevisions operation.
/// </summary>
public sealed record GetV1RulesByIdRevisionsRequest
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?flw_")]
    public required string Id { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }
}
