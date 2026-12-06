using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Draft = new("draft");

    public static readonly State Running = new("running");

    public static readonly State Paused = new("paused");

    public static readonly State Stopped = new("stopped");

    public static readonly State Finished = new("finished");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onRunning,
        Func<TResult> onPaused,
        Func<TResult> onStopped,
        Func<TResult> onFinished,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Running => onRunning(),
            _ when this == Paused => onPaused(),
            _ when this == Stopped => onStopped(),
            _ when this == Finished => onFinished(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onRunning,
        Action onPaused,
        Action onStopped,
        Action onFinished,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Running) onRunning();
        else if (this == Paused) onPaused();
        else if (this == Stopped) onStopped();
        else if (this == Finished) onFinished();
        else otherwise(Value);
    }
}
