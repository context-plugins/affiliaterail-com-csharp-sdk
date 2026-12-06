using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Links;

/// <summary>
/// The inputs of the PostV1Links operation.
/// </summary>
public sealed record PostV1LinksRequest
{
    public required LinkCreate Body { get; init; }
}
