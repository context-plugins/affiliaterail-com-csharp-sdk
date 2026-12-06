using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the PostV1PartnersByIdSso operation.
/// </summary>
public sealed record PostV1PartnersByIdSsoRequest
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?part_")]
    public required string Id { get; init; }

    public V1PartnersSsoRequest? Body { get; init; }
}
