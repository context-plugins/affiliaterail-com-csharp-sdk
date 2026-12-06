using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Links;

/// <summary>
/// The inputs of the PostV1LinksById operation.
/// </summary>
public sealed record PostV1LinksByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?lnk_")]
    public required string Id { get; init; }

    public required LinkUpdate Body { get; init; }
}
