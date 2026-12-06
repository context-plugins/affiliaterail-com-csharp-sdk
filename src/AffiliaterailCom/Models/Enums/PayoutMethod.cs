using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PayoutMethod>))]
public sealed class PayoutMethod : OpenStringEnum<PayoutMethod>
{
    private PayoutMethod(string value) : base(value)
    {
    }

    public static readonly PayoutMethod Paypal = new("paypal");

    public static readonly PayoutMethod Wise = new("wise");

    public static readonly PayoutMethod BankTransfer = new("bank_transfer");

    public static readonly PayoutMethod Wire = new("wire");

    public static readonly PayoutMethod Crypto = new("crypto");

    public static readonly PayoutMethod Payoneer = new("payoneer");

    public TResult Match<TResult>(Func<TResult> onPaypal,
        Func<TResult> onWise,
        Func<TResult> onBankTransfer,
        Func<TResult> onWire,
        Func<TResult> onCrypto,
        Func<TResult> onPayoneer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paypal => onPaypal(),
            _ when this == Wise => onWise(),
            _ when this == BankTransfer => onBankTransfer(),
            _ when this == Wire => onWire(),
            _ when this == Crypto => onCrypto(),
            _ when this == Payoneer => onPayoneer(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaypal,
        Action onWise,
        Action onBankTransfer,
        Action onWire,
        Action onCrypto,
        Action onPayoneer,
        Action<string> otherwise)
    {
        if (this == Paypal) onPaypal();
        else if (this == Wise) onWise();
        else if (this == BankTransfer) onBankTransfer();
        else if (this == Wire) onWire();
        else if (this == Crypto) onCrypto();
        else if (this == Payoneer) onPayoneer();
        else otherwise(Value);
    }
}
