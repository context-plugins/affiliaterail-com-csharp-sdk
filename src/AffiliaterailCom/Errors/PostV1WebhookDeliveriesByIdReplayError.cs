using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1WebhookDeliveriesByIdReplayError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private PostV1WebhookDeliveriesByIdReplayError(Optional<Error> errorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static PostV1WebhookDeliveriesByIdReplayError AsError(Error value) =>
        new(Optional<Error>.Some(value), default);

    private static PostV1WebhookDeliveriesByIdReplayError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(PostV1WebhookDeliveriesByIdReplayError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostV1WebhookDeliveriesByIdReplayError)} holds no value.");
    }

    private static Task<PostV1WebhookDeliveriesByIdReplayError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1WebhookDeliveriesByIdReplayError> Response { get; } = new(Create);
}
