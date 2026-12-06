using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Op>))]
public sealed class Op : OpenStringEnum<Op>
{
    private Op(string value) : base(value)
    {
    }

    public static readonly Op Eq = new("eq");

    public static readonly Op Neq = new("neq");

    public static readonly Op Gt = new("gt");

    public static readonly Op Gte = new("gte");

    public static readonly Op Lt = new("lt");

    public static readonly Op Lte = new("lte");

    public static readonly Op Between = new("between");

    public static readonly Op In = new("in");

    public static readonly Op NotIn = new("not_in");

    public static readonly Op Contains = new("contains");

    public static readonly Op StartsWith = new("starts_with");

    public static readonly Op IsTrue = new("is_true");

    public static readonly Op IsFalse = new("is_false");

    public TResult Match<TResult>(Func<TResult> onEq,
        Func<TResult> onNeq,
        Func<TResult> onGt,
        Func<TResult> onGte,
        Func<TResult> onLt,
        Func<TResult> onLte,
        Func<TResult> onBetween,
        Func<TResult> onIn,
        Func<TResult> onNotIn,
        Func<TResult> onContains,
        Func<TResult> onStartsWith,
        Func<TResult> onIsTrue,
        Func<TResult> onIsFalse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eq => onEq(),
            _ when this == Neq => onNeq(),
            _ when this == Gt => onGt(),
            _ when this == Gte => onGte(),
            _ when this == Lt => onLt(),
            _ when this == Lte => onLte(),
            _ when this == Between => onBetween(),
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ when this == Contains => onContains(),
            _ when this == StartsWith => onStartsWith(),
            _ when this == IsTrue => onIsTrue(),
            _ when this == IsFalse => onIsFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onEq,
        Action onNeq,
        Action onGt,
        Action onGte,
        Action onLt,
        Action onLte,
        Action onBetween,
        Action onIn,
        Action onNotIn,
        Action onContains,
        Action onStartsWith,
        Action onIsTrue,
        Action onIsFalse,
        Action<string> otherwise)
    {
        if (this == Eq) onEq();
        else if (this == Neq) onNeq();
        else if (this == Gt) onGt();
        else if (this == Gte) onGte();
        else if (this == Lt) onLt();
        else if (this == Lte) onLte();
        else if (this == Between) onBetween();
        else if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else if (this == Contains) onContains();
        else if (this == StartsWith) onStartsWith();
        else if (this == IsTrue) onIsTrue();
        else if (this == IsFalse) onIsFalse();
        else otherwise(Value);
    }
}
