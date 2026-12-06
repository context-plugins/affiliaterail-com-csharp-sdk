using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.CommissionRules;

/// <summary>
/// The inputs of the GetV1RulesById operation.
/// </summary>
public sealed record GetV1RulesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?flw_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: group, partner
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
