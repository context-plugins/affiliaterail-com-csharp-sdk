using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Clicks;

/// <summary>
/// The inputs of the GetV1ClicksById operation.
/// </summary>
public sealed record GetV1ClicksByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>clk_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?clk_")]
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner, link, referral
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
