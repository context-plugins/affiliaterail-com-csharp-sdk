using System;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Enum;

namespace AffiliaterailCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeError>))]
public sealed class TypeError : OpenStringEnum<TypeError>
{
    private TypeError(string value) : base(value)
    {
    }

    public static readonly TypeError AuthenticationError = new("authentication_error");

    public static readonly TypeError PermissionError = new("permission_error");

    public static readonly TypeError InvalidRequestError = new("invalid_request_error");

    public static readonly TypeError NotFoundError = new("not_found_error");

    public static readonly TypeError ConflictError = new("conflict_error");

    public static readonly TypeError RateLimitError = new("rate_limit_error");

    public static readonly TypeError PlanError = new("plan_error");

    public static readonly TypeError NotImplementedError = new("not_implemented_error");

    public static readonly TypeError ApiError = new("api_error");

    public TResult Match<TResult>(Func<TResult> onAuthenticationError,
        Func<TResult> onPermissionError,
        Func<TResult> onInvalidRequestError,
        Func<TResult> onNotFoundError,
        Func<TResult> onConflictError,
        Func<TResult> onRateLimitError,
        Func<TResult> onPlanError,
        Func<TResult> onNotImplementedError,
        Func<TResult> onApiError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuthenticationError => onAuthenticationError(),
            _ when this == PermissionError => onPermissionError(),
            _ when this == InvalidRequestError => onInvalidRequestError(),
            _ when this == NotFoundError => onNotFoundError(),
            _ when this == ConflictError => onConflictError(),
            _ when this == RateLimitError => onRateLimitError(),
            _ when this == PlanError => onPlanError(),
            _ when this == NotImplementedError => onNotImplementedError(),
            _ when this == ApiError => onApiError(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthenticationError,
        Action onPermissionError,
        Action onInvalidRequestError,
        Action onNotFoundError,
        Action onConflictError,
        Action onRateLimitError,
        Action onPlanError,
        Action onNotImplementedError,
        Action onApiError,
        Action<string> otherwise)
    {
        if (this == AuthenticationError) onAuthenticationError();
        else if (this == PermissionError) onPermissionError();
        else if (this == InvalidRequestError) onInvalidRequestError();
        else if (this == NotFoundError) onNotFoundError();
        else if (this == ConflictError) onConflictError();
        else if (this == RateLimitError) onRateLimitError();
        else if (this == PlanError) onPlanError();
        else if (this == NotImplementedError) onNotImplementedError();
        else if (this == ApiError) onApiError();
        else otherwise(Value);
    }
}
