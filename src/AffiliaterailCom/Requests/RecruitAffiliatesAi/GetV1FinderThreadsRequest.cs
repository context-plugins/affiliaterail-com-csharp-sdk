using System.ComponentModel.DataAnnotations;
using AffiliaterailCom.Models.Enums;

namespace AffiliaterailCom.Requests.RecruitAffiliatesAi;

/// <summary>
/// The inputs of the GetV1FinderThreads operation.
/// </summary>
public sealed record GetV1FinderThreadsRequest
{
    /// <summary>
    /// <c>replies</c> (the default): every thread they've written on. <c>needs_reply</c>: their message is the latest and it's interested or a question. <c>snoozed</c>, or <c>all</c> for everything sent.
    /// </summary>
    public ViewGetV1FinderThreads? View { get; init; }

    /// <summary>
    /// One kind of reply
    /// </summary>
    public Filter? Filter { get; init; }

    /// <summary>
    /// One mailbox, from <c>GET /settings</c>
    /// </summary>
    [RegularExpression("^(sample_)?fin_")]
    public string? InboxId { get; init; }

    /// <summary>
    /// A teammate's <c>user_id</c> from <c>GET /team</c>, or <c>unassigned</c>
    /// </summary>
    public string? OwnerUserId { get; init; }

    public Stage? Stage { get; init; }

    /// <summary>
    /// Prefixed id (<c>fca_…</c>)
    /// </summary>
    [RegularExpression("^(sample_)?fca_")]
    public string? CampaignId { get; init; }

    /// <summary>
    /// 1 to 100, default 25
    /// </summary>
    public string? Limit { get; init; }

    /// <summary>
    /// <c>next_cursor</c> from the previous page, with the same filters
    /// </summary>
    public string? Cursor { get; init; }
}
