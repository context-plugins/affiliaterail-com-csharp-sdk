using AffiliaterailCom.Models.AnyOf;

namespace AffiliaterailCom.Requests.Programs;

/// <summary>
/// The inputs of the GetV1Programs operation.
/// </summary>
public sealed record GetV1ProgramsRequest
{
    public string? Limit { get; init; }

    public string? StartingAfter { get; init; }

    public string? EndingBefore { get; init; }

    public Include? Include { get; init; }
}
