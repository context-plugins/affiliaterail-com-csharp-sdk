using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Tags;

/// <summary>
/// The inputs of the PostV1Tags operation.
/// </summary>
public sealed record PostV1TagsRequest
{
    public required TagCreate Body { get; init; }
}
