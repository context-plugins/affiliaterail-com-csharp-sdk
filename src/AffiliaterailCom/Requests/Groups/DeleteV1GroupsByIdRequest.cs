using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Groups;

/// <summary>
/// The inputs of the DeleteV1GroupsById operation.
/// </summary>
public sealed record DeleteV1GroupsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>grp_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?grp_")]
    public required string Id { get; init; }
}
