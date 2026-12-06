using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Sales;

/// <summary>
/// The inputs of the PostV1SalesByIdRefund operation.
/// </summary>
public sealed record PostV1SalesByIdRefundRequest
{
    /// <summary>
    /// Prefixed id (<c>sale_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?sale_")]
    public required string Id { get; init; }

    public V1SalesRefundRequest? Body { get; init; }
}
