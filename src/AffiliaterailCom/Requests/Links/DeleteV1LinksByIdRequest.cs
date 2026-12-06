using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Links;

/// <summary>
/// The inputs of the DeleteV1LinksById operation.
/// </summary>
public sealed record DeleteV1LinksByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>lnk_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?lnk_")]
    public required string Id { get; init; }
}
