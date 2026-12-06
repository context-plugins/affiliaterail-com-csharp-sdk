using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the PostV1PartnersById operation.
/// </summary>
public sealed record PostV1PartnersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>part_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?part_")]
    public required string Id { get; init; }

    public required PartnerUpdate Body { get; init; }
}
