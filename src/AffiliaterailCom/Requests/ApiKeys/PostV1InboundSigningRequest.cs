using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.ApiKeys;

/// <summary>
/// The inputs of the PostV1InboundSigning operation.
/// </summary>
public sealed record PostV1InboundSigningRequest
{
    public required InboundSigningUpdate Body { get; init; }
}
