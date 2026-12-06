using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Applications;

/// <summary>
/// The inputs of the GetV1ApplicationsById operation.
/// </summary>
public sealed record GetV1ApplicationsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>app_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?app_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, group
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
