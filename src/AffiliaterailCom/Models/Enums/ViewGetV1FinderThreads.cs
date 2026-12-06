using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>replies</c> (the default): every thread they've written on. <c>needs_reply</c>: their message is the latest and it's interested or a question. <c>snoozed</c>, or <c>all</c> for everything sent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ViewGetV1FinderThreads>))]
public sealed class ViewGetV1FinderThreads : OpenStringEnum<ViewGetV1FinderThreads>
{
    private ViewGetV1FinderThreads(string value) : base(value)
    {
    }

    public static readonly ViewGetV1FinderThreads Replies = new("replies");

    public static readonly ViewGetV1FinderThreads NeedsReply = new("needs_reply");

    public static readonly ViewGetV1FinderThreads Snoozed = new("snoozed");

    public static readonly ViewGetV1FinderThreads All = new("all");

    public TResult Match<TResult>(Func<TResult> onReplies,
        Func<TResult> onNeedsReply,
        Func<TResult> onSnoozed,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replies => onReplies(),
            _ when this == NeedsReply => onNeedsReply(),
            _ when this == Snoozed => onSnoozed(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplies, Action onNeedsReply, Action onSnoozed, Action onAll, Action<string> otherwise)
    {
        if (this == Replies) onReplies();
        else if (this == NeedsReply) onNeedsReply();
        else if (this == Snoozed) onSnoozed();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
