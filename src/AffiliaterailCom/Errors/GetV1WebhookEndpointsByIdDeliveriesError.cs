using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class GetV1WebhookEndpointsByIdDeliveriesError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private GetV1WebhookEndpointsByIdDeliveriesError(Optional<Error> errorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static GetV1WebhookEndpointsByIdDeliveriesError AsError(Error value) =>
        new(Optional<Error>.Some(value), default);

    private static GetV1WebhookEndpointsByIdDeliveriesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetV1WebhookEndpointsByIdDeliveriesError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetV1WebhookEndpointsByIdDeliveriesError)} holds no value.");
    }

    private static Task<GetV1WebhookEndpointsByIdDeliveriesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetV1WebhookEndpointsByIdDeliveriesError> Response { get; } = new(Create);
}
