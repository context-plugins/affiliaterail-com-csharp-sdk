using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Risk;

/// <summary>
/// The inputs of the PostV1RiskFlagsByIdResolve operation.
/// </summary>
public sealed record PostV1RiskFlagsByIdResolveRequest
{
    [RegularExpression("^(sample_)?rsk_")]
    public required string Id { get; init; }

    public required RiskFlagResolve Body { get; init; }
}
