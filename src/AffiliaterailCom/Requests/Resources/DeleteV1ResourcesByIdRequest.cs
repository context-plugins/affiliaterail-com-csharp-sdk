using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Resources;

/// <summary>
/// The inputs of the DeleteV1ResourcesById operation.
/// </summary>
public sealed record DeleteV1ResourcesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>res_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?res_")]
    public required string Id { get; init; }
}
