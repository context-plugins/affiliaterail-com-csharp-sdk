using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.PayoutBatches;

/// <summary>
/// The inputs of the PostV1PayoutBatches operation.
/// </summary>
public sealed record PostV1PayoutBatchesRequest
{
    public required PayoutBatchCreate Body { get; init; }
}
