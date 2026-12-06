using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Partners;

/// <summary>
/// The inputs of the PostV1Partners operation.
/// </summary>
public sealed record PostV1PartnersRequest
{
    public required PartnerCreate Body { get; init; }
}
