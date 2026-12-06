using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Clicks;

/// <summary>
/// The inputs of the PostV1Clicks operation.
/// </summary>
public sealed record PostV1ClicksRequest
{
    public required ClickCreate Body { get; init; }
}
