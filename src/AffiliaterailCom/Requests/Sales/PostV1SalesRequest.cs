using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Sales;

/// <summary>
/// The inputs of the PostV1Sales operation.
/// </summary>
public sealed record PostV1SalesRequest
{
    public required SaleCreate Body { get; init; }
}
