using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Customers;

/// <summary>
/// The inputs of the PostV1Customers operation.
/// </summary>
public sealed record PostV1CustomersRequest
{
    public required CustomerCreate Body { get; init; }
}
