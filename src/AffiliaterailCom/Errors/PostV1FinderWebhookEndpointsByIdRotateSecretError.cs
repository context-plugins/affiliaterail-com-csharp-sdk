using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1FinderWebhookEndpointsByIdRotateSecretError : ApiError
{
    private readonly Optional<FinderError> _finderErrorValue;

    private PostV1FinderWebhookEndpointsByIdRotateSecretError(Optional<FinderError> finderErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _finderErrorValue = finderErrorValue;
    }

    private static PostV1FinderWebhookEndpointsByIdRotateSecretError AsFinderError(FinderError value) =>
        new(Optional<FinderError>.Some(value), default);

    private static PostV1FinderWebhookEndpointsByIdRotateSecretError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetFinderError([NotNullWhen(true)] out FinderError? value) =>
        _finderErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FinderError, TResult> onFinderError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFinderError(out var finderErrorValue) => onFinderError(finderErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(PostV1FinderWebhookEndpointsByIdRotateSecretError)} holds no value.")
        };

    public void Match(Action<FinderError> onFinderError, Action<RawError> otherwise)
    {
        if (TryGetFinderError(out var finderErrorValue)) onFinderError(finderErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(PostV1FinderWebhookEndpointsByIdRotateSecretError)} holds no value.");
    }

    private static Task<PostV1FinderWebhookEndpointsByIdRotateSecretError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 402 or 403 or 404 or 409 or 422 or 429 or 501 => response.Json<FinderError>().As(
                AsFinderError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1FinderWebhookEndpointsByIdRotateSecretError> Response { get; } = new(Create);
}
