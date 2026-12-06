using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Groups;

/// <summary>
/// The inputs of the PostV1GroupsById operation.
/// </summary>
public sealed record PostV1GroupsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?grp_")]
    public required string Id { get; init; }

    public required GroupUpdate Body { get; init; }
}
