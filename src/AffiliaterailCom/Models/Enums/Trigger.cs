using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Trigger>))]
public sealed class Trigger : OpenStringEnum<Trigger>
{
    private Trigger(string value) : base(value)
    {
    }

    public static readonly Trigger NewPayment = new("new_payment");

    public static readonly Trigger NewSignup = new("new_signup");

    public TResult Match<TResult>(Func<TResult> onNewPayment,
        Func<TResult> onNewSignup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewPayment => onNewPayment(),
            _ when this == NewSignup => onNewSignup(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewPayment, Action onNewSignup, Action<string> otherwise)
    {
        if (this == NewPayment) onNewPayment();
        else if (this == NewSignup) onNewSignup();
        else otherwise(Value);
    }
}
