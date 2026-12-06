using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Applications;

/// <summary>
/// The inputs of the PostV1ApplicationsByIdReject operation.
/// </summary>
public sealed record PostV1ApplicationsByIdRejectRequest
{
    /// <summary>
    /// Prefixed id (<c>app_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?app_")]
    public required string Id { get; init; }

    public ApplicationReject? Body { get; init; }
}
