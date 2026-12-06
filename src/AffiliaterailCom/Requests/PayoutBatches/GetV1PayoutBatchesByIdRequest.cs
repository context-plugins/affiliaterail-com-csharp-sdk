using System.ComponentModel.DataAnnotations;

namespace AffiliaterailCom.Requests.PayoutBatches;

/// <summary>
/// The inputs of the GetV1PayoutBatchesById operation.
/// </summary>
public sealed record GetV1PayoutBatchesByIdRequest
{
    /// <summary>
    /// Prefixed id (<c>batch_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?batch_")]
    public required string Id { get; init; }
}
