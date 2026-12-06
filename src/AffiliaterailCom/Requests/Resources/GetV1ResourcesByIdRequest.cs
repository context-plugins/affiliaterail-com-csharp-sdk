using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Resources;

/// <summary>
/// The inputs of the GetV1ResourcesById operation.
/// </summary>
public sealed record GetV1ResourcesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>res_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?res_")]
    public required string Id { get; init; }
}
