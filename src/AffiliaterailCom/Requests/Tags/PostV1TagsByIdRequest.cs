using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Tags;

/// <summary>
/// The inputs of the PostV1TagsById operation.
/// </summary>
public sealed record PostV1TagsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>tag_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?tag_")]
    public required string Id { get; init; }

    public required TagUpdate Body { get; init; }
}
