using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderDealsById operation.
/// </summary>
public sealed record PostV1FinderDealsByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>fdl_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fdl_")]
    public required string Id { get; init; }

    public required FinderDealUpdate Body { get; init; }
}
