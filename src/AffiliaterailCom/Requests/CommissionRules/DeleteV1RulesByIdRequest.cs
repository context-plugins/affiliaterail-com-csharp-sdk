using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.CommissionRules;

/// <summary>
/// The inputs of the DeleteV1RulesById operation.
/// </summary>
public sealed record DeleteV1RulesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?flw_")]
    public required string Id { get; init; }
}
