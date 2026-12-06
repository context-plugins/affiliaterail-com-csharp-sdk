using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.Risk;

/// <summary>
/// The inputs of the GetV1RiskFlags operation.
/// </summary>
public sealed record GetV1RiskFlagsRequest
{
    public required string ProgramId { get; init; }

    public StatusOpen? Status { get; init; }

    public string? PartnerId { get; init; }

    /// <summary>
    /// 1 to 100, default 50
    /// </summary>
    public string? Limit { get; init; }

    public string? Offset { get; init; }
}
