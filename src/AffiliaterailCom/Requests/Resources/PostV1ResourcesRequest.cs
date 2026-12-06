using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Resources;

/// <summary>
/// The inputs of the PostV1Resources operation.
/// </summary>
public sealed record PostV1ResourcesRequest
{
    public required ResourceCreate Body { get; init; }
}
