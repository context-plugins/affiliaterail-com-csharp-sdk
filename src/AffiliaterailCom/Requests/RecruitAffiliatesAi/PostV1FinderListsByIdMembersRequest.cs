using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the PostV1FinderListsByIdMembers operation.
/// </summary>
public sealed record PostV1FinderListsByIdMembersRequest
{
    /// <summary>
    /// Prefixed id (<c>fls_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fls_")]
    public required string Id { get; init; }

    public required FinderListMembers Body { get; init; }
}
