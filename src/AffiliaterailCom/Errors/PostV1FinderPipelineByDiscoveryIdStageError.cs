using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1FinderPipelineByDiscoveryIdStageError : ApiError
{
    private readonly Optional<FinderError> _finderErrorValue;

    private PostV1FinderPipelineByDiscoveryIdStageError(Optional<FinderError> finderErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _finderErrorValue = finderErrorValue;
    }

    private static PostV1FinderPipelineByDiscoveryIdStageError AsFinderError(FinderError value) =>
        new(Optional<FinderError>.Some(value), default);

    private static PostV1FinderPipelineByDiscoveryIdStageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetFinderError([NotNullWhen(true)] out FinderError? value) =>
        _finderErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FinderError, TResult> onFinderError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFinderError(out var finderErrorValue) => onFinderError(finderErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(PostV1FinderPipelineByDiscoveryIdStageError)} holds no value.")
        };

    public void Match(Action<FinderError> onFinderError, Action<RawError> otherwise)
    {
        if (TryGetFinderError(out var finderErrorValue)) onFinderError(finderErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(PostV1FinderPipelineByDiscoveryIdStageError)} holds no value.");
    }

    private static Task<PostV1FinderPipelineByDiscoveryIdStageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 402 or 403 or 404 or 409 or 422 or 429 or 501 => response.Json<FinderError>().As(
                AsFinderError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1FinderPipelineByDiscoveryIdStageError> Response { get; } = new(Create);
}
