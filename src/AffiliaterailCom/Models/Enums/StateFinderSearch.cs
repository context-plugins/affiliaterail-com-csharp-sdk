using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateFinderSearch>))]
public sealed class StateFinderSearch : OpenStringEnum<StateFinderSearch>
{
    private StateFinderSearch(string value) : base(value)
    {
    }

    public static readonly StateFinderSearch Queued = new("queued");

    public static readonly StateFinderSearch Running = new("running");

    public static readonly StateFinderSearch Done = new("done");

    public static readonly StateFinderSearch Failed = new("failed");

    public static readonly StateFinderSearch StoppedAtCeiling = new("stopped_at_ceiling");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onDone,
        Func<TResult> onFailed,
        Func<TResult> onStoppedAtCeiling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Done => onDone(),
            _ when this == Failed => onFailed(),
            _ when this == StoppedAtCeiling => onStoppedAtCeiling(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onDone,
        Action onFailed,
        Action onStoppedAtCeiling,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Done) onDone();
        else if (this == Failed) onFailed();
        else if (this == StoppedAtCeiling) onStoppedAtCeiling();
        else otherwise(Value);
    }
}
