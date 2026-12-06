using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Risk;

/// <summary>
/// The inputs of the GetV1RiskFlagsById operation.
/// </summary>
public sealed record GetV1RiskFlagsByIdRequest
{
    [RegularExpression("^(sample_)?rsk_")]
    public required string Id { get; init; }
}
