using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AffiliaterailCom.Core.ErrorResponse;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Models;

namespace AffiliaterailCom.Errors;

public sealed class PostV1PartnersError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1Partners409ErrorPostV1Partners> _v1Partners409ErrorPostV1PartnersValue;

    private PostV1PartnersError(Optional<Error> errorValue,
        Optional<V1Partners409ErrorPostV1Partners> v1Partners409ErrorPostV1PartnersValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _v1Partners409ErrorPostV1PartnersValue = v1Partners409ErrorPostV1PartnersValue;
    }

    private static PostV1PartnersError AsError(Error value) => new(Optional<Error>.Some(value), default, default);

    private static PostV1PartnersError AsV1Partners409ErrorPostV1Partners(V1Partners409ErrorPostV1Partners value) =>
        new(default, Optional<V1Partners409ErrorPostV1Partners>.Some(value), default);

    private static PostV1PartnersError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1Partners409ErrorPostV1Partners([NotNullWhen(true)] out V1Partners409ErrorPostV1Partners? value) =>
        _v1Partners409ErrorPostV1PartnersValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<V1Partners409ErrorPostV1Partners, TResult> onV1Partners409ErrorPostV1Partners,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1Partners409ErrorPostV1Partners(
                out var v1Partners409ErrorPostV1PartnersValue) => onV1Partners409ErrorPostV1Partners(
                v1Partners409ErrorPostV1PartnersValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PostV1PartnersError)} holds no value.")
        };

    public void Match(Action<Error> onError,
        Action<V1Partners409ErrorPostV1Partners> onV1Partners409ErrorPostV1Partners,
        Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1Partners409ErrorPostV1Partners(
            out var v1Partners409ErrorPostV1PartnersValue)) onV1Partners409ErrorPostV1Partners(
            v1Partners409ErrorPostV1PartnersValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PostV1PartnersError)} holds no value.");
    }

    private static Task<PostV1PartnersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 422 or 429 => response.Json<Error>().As(AsError),
            409 => response.Json<V1Partners409ErrorPostV1Partners>().As(AsV1Partners409ErrorPostV1Partners),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PostV1PartnersError> Response { get; } = new(Create);
}
