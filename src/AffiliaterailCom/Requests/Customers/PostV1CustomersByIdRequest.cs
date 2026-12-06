using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Customers;

/// <summary>
/// The inputs of the PostV1CustomersById operation.
/// </summary>
public sealed record PostV1CustomersByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>cus_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?cus_")]
    public required string Id { get; init; }

    public required CustomerUpdate Body { get; init; }
}
