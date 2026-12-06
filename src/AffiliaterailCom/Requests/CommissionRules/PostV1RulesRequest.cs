using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.CommissionRules;

/// <summary>
/// The inputs of the PostV1Rules operation.
/// </summary>
public sealed record PostV1RulesRequest
{
    public required RuleCreate Body { get; init; }
}
