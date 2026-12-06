using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.Customers;

/// <summary>
/// The inputs of the DeleteV1CustomersById operation.
/// </summary>
public sealed record DeleteV1CustomersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cus_")]
    public required string Id { get; init; }
}
