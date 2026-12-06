using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Resources;

/// <summary>
/// The inputs of the PostV1ResourcesById operation.
/// </summary>
public sealed record PostV1ResourcesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>res_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?res_")]
    public required string Id { get; init; }

    public required ResourceUpdate Body { get; init; }
}
