namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the GetV1Sequences operation.
/// </summary>
public sealed record GetV1SequencesRequest
{
    public required string ProgramId { get; init; }
}
