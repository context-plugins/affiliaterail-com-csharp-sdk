using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Requests.Messaging;

/// <summary>
/// The inputs of the PostV1SequencesByIdResume operation.
/// </summary>
public sealed record PostV1SequencesByIdResumeRequest
{
    [RegularExpression("^(sample_)?seq_")]
    public required string Id { get; init; }

    public required SequenceResume Body { get; init; }
}
