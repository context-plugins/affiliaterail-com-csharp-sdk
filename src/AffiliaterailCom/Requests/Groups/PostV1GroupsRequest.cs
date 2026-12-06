using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Groups;

/// <summary>
/// The inputs of the PostV1Groups operation.
/// </summary>
public sealed record PostV1GroupsRequest
{
    public required GroupCreate Body { get; init; }
}
