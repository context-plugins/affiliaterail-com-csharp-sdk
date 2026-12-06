using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

/// <summary>
/// <c>activated</c> can't be set by hand: agree the terms and add them to AffiliateRail in the app.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StageFinderStageChange>))]
public sealed class StageFinderStageChange : OpenStringEnum<StageFinderStageChange>
{
    private StageFinderStageChange(string value) : base(value)
    {
    }

    public static readonly StageFinderStageChange Saved = new("saved");

    public static readonly StageFinderStageChange Contacting = new("contacting");

    public static readonly StageFinderStageChange Replied = new("replied");

    public static readonly StageFinderStageChange Negotiating = new("negotiating");

    public static readonly StageFinderStageChange Onboarding = new("onboarding");

    public static readonly StageFinderStageChange Activated = new("activated");

    public static readonly StageFinderStageChange NoReply = new("no_reply");

    public static readonly StageFinderStageChange Declined = new("declined");

    public static readonly StageFinderStageChange OnHold = new("on_hold");

    public TResult Match<TResult>(Func<TResult> onSaved,
        Func<TResult> onContacting,
        Func<TResult> onReplied,
        Func<TResult> onNegotiating,
        Func<TResult> onOnboarding,
        Func<TResult> onActivated,
        Func<TResult> onNoReply,
        Func<TResult> onDeclined,
        Func<TResult> onOnHold,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saved => onSaved(),
            _ when this == Contacting => onContacting(),
            _ when this == Replied => onReplied(),
            _ when this == Negotiating => onNegotiating(),
            _ when this == Onboarding => onOnboarding(),
            _ when this == Activated => onActivated(),
            _ when this == NoReply => onNoReply(),
            _ when this == Declined => onDeclined(),
            _ when this == OnHold => onOnHold(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaved,
        Action onContacting,
        Action onReplied,
        Action onNegotiating,
        Action onOnboarding,
        Action onActivated,
        Action onNoReply,
        Action onDeclined,
        Action onOnHold,
        Action<string> otherwise)
    {
        if (this == Saved) onSaved();
        else if (this == Contacting) onContacting();
        else if (this == Replied) onReplied();
        else if (this == Negotiating) onNegotiating();
        else if (this == Onboarding) onOnboarding();
        else if (this == Activated) onActivated();
        else if (this == NoReply) onNoReply();
        else if (this == Declined) onDeclined();
        else if (this == OnHold) onOnHold();
        else otherwise(Value);
    }
}
