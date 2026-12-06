using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the PostV1SequencesByIdPause operation.
/// </summary>
public sealed record PostV1SequencesByIdPauseRequest
{
    [RegularExpression("^(sample_)?seq_")]
    public required string Id { get; init; }

    public required SequenceAction Body { get; init; }
}
