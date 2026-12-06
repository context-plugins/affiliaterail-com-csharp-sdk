using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Balances;

/// <summary>
/// The inputs of the GetV1BalancesById operation.
/// </summary>
public sealed record GetV1BalancesByIdRequest
{
    public required string Id { get; init; }

    /// <summary>
    /// Relations to embed: partner
    /// </summary>
    public Expand? Expand { get; init; }

    /// <summary>
    /// Nothing to include on this resource
    /// </summary>
    public Include? Include { get; init; }
}
