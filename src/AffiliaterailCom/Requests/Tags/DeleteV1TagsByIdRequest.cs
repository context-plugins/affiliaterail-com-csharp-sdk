using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Tags;

/// <summary>
/// The inputs of the DeleteV1TagsById operation.
/// </summary>
public sealed record DeleteV1TagsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>tag_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?tag_")]
    public required string Id { get; init; }
}
