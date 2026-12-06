using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Applications;

/// <summary>
/// The inputs of the PostV1ApplicationsByIdApprove operation.
/// </summary>
public sealed record PostV1ApplicationsByIdApproveRequest
{
    /// <summary>
    /// Prefixed id (<c>app_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?app_")]
    public required string Id { get; init; }
}
