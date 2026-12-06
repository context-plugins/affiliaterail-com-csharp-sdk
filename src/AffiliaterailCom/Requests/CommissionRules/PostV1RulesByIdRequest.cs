using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.CommissionRules;

/// <summary>
/// The inputs of the PostV1RulesById operation.
/// </summary>
public sealed record PostV1RulesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>flw_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?flw_")]
    public required string Id { get; init; }

    public required RuleUpdate Body { get; init; }
}
