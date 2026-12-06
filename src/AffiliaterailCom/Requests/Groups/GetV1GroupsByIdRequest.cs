using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Groups;

/// <summary>
/// The inputs of the GetV1GroupsById operation.
/// </summary>
public sealed record GetV1GroupsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?grp_")]
    public required string Id { get; init; }

    /// <summary>
    /// No relations on this resource
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Extras to include: stats
    /// </summary>
    public Include? Include { get; init; }
}
