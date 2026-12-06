using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAffiliaterailComMessagingApi>))]
public sealed class StatusAffiliaterailComMessagingApi : OpenStringEnum<StatusAffiliaterailComMessagingApi>
{
    private StatusAffiliaterailComMessagingApi(string value) : base(value)
    {
    }

    public static readonly StatusAffiliaterailComMessagingApi Draft = new("draft");

    public static readonly StatusAffiliaterailComMessagingApi Scheduled = new("scheduled");

    public static readonly StatusAffiliaterailComMessagingApi Sending = new("sending");

    public static readonly StatusAffiliaterailComMessagingApi Paused = new("paused");

    public static readonly StatusAffiliaterailComMessagingApi Sent = new("sent");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onScheduled,
        Func<TResult> onSending,
        Func<TResult> onPaused,
        Func<TResult> onSent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Sending => onSending(),
            _ when this == Paused => onPaused(),
            _ when this == Sent => onSent(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onScheduled,
        Action onSending,
        Action onPaused,
        Action onSent,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Scheduled) onScheduled();
        else if (this == Sending) onSending();
        else if (this == Paused) onPaused();
        else if (this == Sent) onSent();
        else otherwise(Value);
    }
}
